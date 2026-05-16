namespace InventoryManagement.Models;

public class DashboardViewModel
{
    public int TotalProducts { get; set; }
    public int TotalSuppliers { get; set; }
    public int LowStockCount { get; set; }
    public int TotalStockIn { get; set; }
    public int TotalStockOut { get; set; }
    public decimal TotalInventoryValue { get; set; }

    public List<Product> LowStockProducts { get; set; } = new();
    public List<StockTransaction> RecentTransactions { get; set; } = new();
    public List<MonthlyStockData> MonthlyChart { get; set; } = new();
}

public class MonthlyStockData
{
    public string Month { get; set; } = string.Empty;   // "Jan", "Feb" …
    public int    StockIn  { get; set; }
    public int    StockOut { get; set; }
}

public class NotificationItem
{
    public string Type    { get; set; } = "info";  // warn | info | success | danger
    public string Icon    { get; set; } = "🔔";
    public string Title   { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Time    { get; set; } = string.Empty;
}
