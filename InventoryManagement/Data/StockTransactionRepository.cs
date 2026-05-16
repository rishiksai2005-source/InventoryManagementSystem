using InventoryManagement.Models;
using Microsoft.Data.SqlClient;

namespace InventoryManagement.Data;

public class StockTransactionRepository
{
    private readonly string _connectionString;

    public StockTransactionRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public List<StockTransaction> GetAll(int? productId = null, string? type = null, int top = 100)
    {
        var list = new List<StockTransaction>();

        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        var sql = $@"
            SELECT TOP (@Top)
                   st.TransactionId, st.ProductId, p.Name AS ProductName, p.SKU,
                   st.TransactionType, st.Quantity, st.Remarks,
                   st.TransactionDate, st.CreatedBy
            FROM   StockTransactions st
            JOIN   Products p ON p.ProductId = st.ProductId
            WHERE  (@ProductId IS NULL OR st.ProductId = @ProductId)
              AND  (@Type IS NULL OR st.TransactionType = @Type)
            ORDER BY st.TransactionDate DESC";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Top",       top);
        cmd.Parameters.AddWithValue("@ProductId", (object?)productId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Type",      (object?)type      ?? DBNull.Value);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(MapTransaction(reader));

        return list;
    }

    public StockTransaction? GetById(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        var sql = @"
            SELECT st.TransactionId, st.ProductId, p.Name AS ProductName, p.SKU,
                   st.TransactionType, st.Quantity, st.Remarks,
                   st.TransactionDate, st.CreatedBy
            FROM   StockTransactions st
            JOIN   Products p ON p.ProductId = st.ProductId
            WHERE  st.TransactionId = @Id";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapTransaction(reader) : null;
    }

    /// <summary>
    /// Records a stock transaction and updates the product's QuantityInStock atomically.
    /// </summary>
    public (bool success, string message) AddTransaction(StockTransaction tx)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        using var dbTx = conn.BeginTransaction();
        try
        {
            // Check current stock for OUT transactions
            if (tx.TransactionType == "OUT")
            {
                using var checkCmd = new SqlCommand(
                    "SELECT QuantityInStock FROM Products WHERE ProductId = @Id", conn, dbTx);
                checkCmd.Parameters.AddWithValue("@Id", tx.ProductId);
                var current = (int)(checkCmd.ExecuteScalar() ?? 0);

                if (current < tx.Quantity)
                {
                    dbTx.Rollback();
                    return (false, $"Insufficient stock. Available: {current}, Requested: {tx.Quantity}");
                }
            }

            // Insert transaction record
            var insertSql = @"
                INSERT INTO StockTransactions
                    (ProductId, TransactionType, Quantity, Remarks, CreatedBy)
                VALUES
                    (@ProductId, @Type, @Qty, @Remarks, @CreatedBy)";

            using var insertCmd = new SqlCommand(insertSql, conn, dbTx);
            insertCmd.Parameters.AddWithValue("@ProductId",  tx.ProductId);
            insertCmd.Parameters.AddWithValue("@Type",       tx.TransactionType);
            insertCmd.Parameters.AddWithValue("@Qty",        tx.Quantity);
            insertCmd.Parameters.AddWithValue("@Remarks",    (object?)tx.Remarks ?? DBNull.Value);
            insertCmd.Parameters.AddWithValue("@CreatedBy",  (object?)tx.CreatedBy ?? DBNull.Value);
            insertCmd.ExecuteNonQuery();

            // Update product stock
            var delta = tx.TransactionType == "IN" ? tx.Quantity : -tx.Quantity;
            using var updateCmd = new SqlCommand(
                "UPDATE Products SET QuantityInStock = QuantityInStock + @Delta WHERE ProductId = @Id",
                conn, dbTx);
            updateCmd.Parameters.AddWithValue("@Delta", delta);
            updateCmd.Parameters.AddWithValue("@Id",    tx.ProductId);
            updateCmd.ExecuteNonQuery();

            dbTx.Commit();
            return (true, "Transaction recorded successfully.");
        }
        catch (Exception ex)
        {
            dbTx.Rollback();
            return (false, $"Error: {ex.Message}");
        }
    }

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
