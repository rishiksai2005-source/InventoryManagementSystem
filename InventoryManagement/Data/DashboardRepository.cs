using InventoryManagement.Models;
using Microsoft.Data.SqlClient;

namespace InventoryManagement.Data;

public class DashboardRepository
{
    private readonly string _connectionString;

    public DashboardRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public DashboardViewModel GetStats()
    {
        var vm = new DashboardViewModel();

        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        // Aggregate stats in one query
        var statsSql = @"
            SELECT
                (SELECT COUNT(*) FROM Products      WHERE IsActive = 1)                          AS TotalProducts,
                (SELECT COUNT(*) FROM Suppliers     WHERE IsActive = 1)                          AS TotalSuppliers,
                (SELECT COUNT(*) FROM Products      WHERE IsActive = 1 AND QuantityInStock <= ReorderLevel) AS LowStockCount,
                (SELECT ISNULL(SUM(Quantity),0) FROM StockTransactions WHERE TransactionType='IN')  AS TotalIn,
                (SELECT ISNULL(SUM(Quantity),0) FROM StockTransactions WHERE TransactionType='OUT') AS TotalOut,
                (SELECT ISNULL(SUM(UnitPrice * QuantityInStock),0) FROM Products WHERE IsActive=1)  AS TotalValue";

        using (var cmd = new SqlCommand(statsSql, conn))
        using (var reader = cmd.ExecuteReader())
        {
            if (reader.Read())
            {
                vm.TotalProducts       = reader.GetInt32(0);
                vm.TotalSuppliers      = reader.GetInt32(1);
                vm.LowStockCount       = reader.GetInt32(2);
                vm.TotalStockIn        = reader.GetInt32(3);
                vm.TotalStockOut       = reader.GetInt32(4);
                vm.TotalInventoryValue = reader.GetDecimal(5);
            }
        }

        // Low-stock products
        var lowSql = @"
            SELECT p.ProductId, p.Name, p.SKU, p.Description, p.Category,
                   p.UnitPrice, p.QuantityInStock, p.ReorderLevel,
                   p.SupplierId, s.Name AS SupplierName, p.IsActive, p.CreatedAt
            FROM   Products p
            LEFT JOIN Suppliers s ON p.SupplierId = s.SupplierId
            WHERE  p.IsActive = 1 AND p.QuantityInStock <= p.ReorderLevel
            ORDER BY p.QuantityInStock ASC";

        using (var cmd = new SqlCommand(lowSql, conn))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
                vm.LowStockProducts.Add(MapProduct(reader));
        }

        // Recent 10 transactions
        var txSql = @"
            SELECT TOP 10
                   st.TransactionId, st.ProductId, p.Name AS ProductName, p.SKU,
                   st.TransactionType, st.Quantity, st.Remarks,
                   st.TransactionDate, st.CreatedBy
            FROM   StockTransactions st
            JOIN   Products p ON p.ProductId = st.ProductId
            ORDER BY st.TransactionDate DESC";

        using (var cmd = new SqlCommand(txSql, conn))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
                vm.RecentTransactions.Add(MapTransaction(reader));
        }

        // Real monthly stock movement — last 12 months
        var chartSql = @"
            SELECT
                YEAR(TransactionDate)  AS Yr,
                MONTH(TransactionDate) AS Mo,
                SUM(CASE WHEN TransactionType='IN'  THEN Quantity ELSE 0 END) AS StockIn,
                SUM(CASE WHEN TransactionType='OUT' THEN Quantity ELSE 0 END) AS StockOut
            FROM StockTransactions
            WHERE TransactionDate >= DATEADD(MONTH, -11, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
            GROUP BY YEAR(TransactionDate), MONTH(TransactionDate)
            ORDER BY Yr, Mo";

        // Build a full 12-month skeleton so months with no data still appear
        var chartMap = new Dictionary<(int y, int m), (int inn, int outt)>();
        using (var cmd = new SqlCommand(chartSql, conn))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                var y = reader.GetInt32(0);
                var m = reader.GetInt32(1);
                chartMap[(y, m)] = (reader.GetInt32(2), reader.GetInt32(3));
            }
        }

        var now = DateTime.Now;
        for (int i = 11; i >= 0; i--)
        {
            var d   = now.AddMonths(-i);
            var key = (d.Year, d.Month);
            chartMap.TryGetValue(key, out var vals);
            vm.MonthlyChart.Add(new MonthlyStockData
            {
                Month    = d.ToString("MMM"),
                StockIn  = vals.inn,
                StockOut = vals.outt
            });
        }

        return vm;
    }

    // ── Real Notifications ────────────────────────────────────────────────────
    public List<NotificationItem> GetNotifications()
    {
        var list = new List<NotificationItem>();

        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        // 1. Low stock alerts — one notification per low-stock product
        var lowSql = @"
            SELECT TOP 5 Name, QuantityInStock, ReorderLevel
            FROM   Products
            WHERE  IsActive = 1 AND QuantityInStock <= ReorderLevel
            ORDER  BY QuantityInStock ASC";

        using (var cmd = new SqlCommand(lowSql, conn))
        using (var r = cmd.ExecuteReader())
        {
            while (r.Read())
            {
                var qty   = r.GetInt32(1);
                var level = r.GetInt32(2);
                list.Add(new NotificationItem
                {
                    Type    = qty == 0 ? "danger" : "warn",
                    Icon    = qty == 0 ? "🚨" : "⚠️",
                    Title   = qty == 0 ? "Out of Stock" : "Low Stock Alert",
                    Message = $"{r.GetString(0)} — {qty} units left (reorder at {level})",
                    Time    = "Now"
                });
            }
        }

        // 2. Recent stock IN transactions (last 5)
        var inSql = @"
            SELECT TOP 5 p.Name, st.Quantity, st.TransactionDate
            FROM   StockTransactions st
            JOIN   Products p ON p.ProductId = st.ProductId
            WHERE  st.TransactionType = 'IN'
            ORDER  BY st.TransactionDate DESC";

        using (var cmd = new SqlCommand(inSql, conn))
        using (var r = cmd.ExecuteReader())
        {
            while (r.Read())
            {
                list.Add(new NotificationItem
                {
                    Type    = "info",
                    Icon    = "📥",
                    Title   = "Stock Received",
                    Message = $"{r.GetInt32(1)} units of {r.GetString(0)} added",
                    Time    = FormatTime(r.GetDateTime(2))
                });
            }
        }

        // 3. Recent stock OUT transactions (last 3)
        var outSql = @"
            SELECT TOP 3 p.Name, st.Quantity, st.TransactionDate
            FROM   StockTransactions st
            JOIN   Products p ON p.ProductId = st.ProductId
            WHERE  st.TransactionType = 'OUT'
            ORDER  BY st.TransactionDate DESC";

        using (var cmd = new SqlCommand(outSql, conn))
        using (var r = cmd.ExecuteReader())
        {
            while (r.Read())
            {
                list.Add(new NotificationItem
                {
                    Type    = "success",
                    Icon    = "📤",
                    Title   = "Stock Dispatched",
                    Message = $"{r.GetInt32(1)} units of {r.GetString(0)} dispatched",
                    Time    = FormatTime(r.GetDateTime(2))
                });
            }
        }

        // 4. New suppliers added in last 7 days
        var supplierSql = @"
            SELECT Name, CreatedAt FROM Suppliers
            WHERE  IsActive = 1
              AND  CreatedAt >= DATEADD(DAY, -7, GETDATE())
            ORDER  BY CreatedAt DESC";

        using (var cmd = new SqlCommand(supplierSql, conn))
        using (var r = cmd.ExecuteReader())
        {
            while (r.Read())
            {
                list.Add(new NotificationItem
                {
                    Type    = "success",
                    Icon    = "🏭",
                    Title   = "New Supplier Added",
                    Message = $"{r.GetString(0)} was registered",
                    Time    = FormatTime(r.GetDateTime(1))
                });
            }
        }

        // Sort: dangers first, then warns, then rest — most recent last
        return list
            .OrderBy(n => n.Type == "danger" ? 0 :
                          n.Type == "warn"   ? 1 :
                          n.Type == "info"   ? 2 : 3)
            .ToList();
    }

    private static string FormatTime(DateTime dt)
    {
        var diff = DateTime.Now - dt;
        if (diff.TotalMinutes < 1)  return "Just now";
        if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes}m ago";
        if (diff.TotalHours   < 24) return $"{(int)diff.TotalHours}h ago";
        if (diff.TotalDays    < 7)  return $"{(int)diff.TotalDays}d ago";
        return dt.ToString("MMM dd");
    }

    private static Product MapProduct(SqlDataReader r) => new()
    {
        ProductId       = r.GetInt32(r.GetOrdinal("ProductId")),
        Name            = r.GetString(r.GetOrdinal("Name")),
        SKU             = r.GetString(r.GetOrdinal("SKU")),
        Category        = r.IsDBNull(r.GetOrdinal("Category"))     ? null : r.GetString(r.GetOrdinal("Category")),
        UnitPrice       = r.GetDecimal(r.GetOrdinal("UnitPrice")),
        QuantityInStock = r.GetInt32(r.GetOrdinal("QuantityInStock")),
        ReorderLevel    = r.GetInt32(r.GetOrdinal("ReorderLevel")),
        SupplierName    = r.IsDBNull(r.GetOrdinal("SupplierName")) ? null : r.GetString(r.GetOrdinal("SupplierName")),
        IsActive        = r.GetBoolean(r.GetOrdinal("IsActive")),
        CreatedAt       = r.GetDateTime(r.GetOrdinal("CreatedAt"))
    };

    private static StockTransaction MapTransaction(SqlDataReader r) => new()
    {
        TransactionId   = r.GetInt32(r.GetOrdinal("TransactionId")),
        ProductId       = r.GetInt32(r.GetOrdinal("ProductId")),
        ProductName     = r.IsDBNull(r.GetOrdinal("ProductName")) ? null : r.GetString(r.GetOrdinal("ProductName")),
        SKU             = r.IsDBNull(r.GetOrdinal("SKU"))         ? null : r.GetString(r.GetOrdinal("SKU")),
        TransactionType = r.GetString(r.GetOrdinal("TransactionType")),
        Quantity        = r.GetInt32(r.GetOrdinal("Quantity")),
        Remarks         = r.IsDBNull(r.GetOrdinal("Remarks"))     ? null : r.GetString(r.GetOrdinal("Remarks")),
        TransactionDate = r.GetDateTime(r.GetOrdinal("TransactionDate")),
        CreatedBy       = r.IsDBNull(r.GetOrdinal("CreatedBy"))   ? null : r.GetString(r.GetOrdinal("CreatedBy"))
    };
}
