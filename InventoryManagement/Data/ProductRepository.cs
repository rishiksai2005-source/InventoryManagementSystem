using InventoryManagement.Models;
using Microsoft.Data.SqlClient;

namespace InventoryManagement.Data;

public class ProductRepository
{
    private readonly string _connectionString;

    public ProductRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    // ── READ ALL ──────────────────────────────────────────────────────────────
    public List<Product> GetAll(string? search = null, string? category = null)
    {
        var products = new List<Product>();

        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        var sql = @"
            SELECT p.ProductId, p.Name, p.SKU, p.Description, p.Category,
                   p.UnitPrice, p.QuantityInStock, p.ReorderLevel,
                   p.SupplierId, s.Name AS SupplierName, p.IsActive, p.CreatedAt
            FROM   Products p
            LEFT JOIN Suppliers s ON p.SupplierId = s.SupplierId
            WHERE  p.IsActive = 1
              AND  (@Search IS NULL OR p.Name LIKE '%' + @Search + '%' OR p.SKU LIKE '%' + @Search + '%')
              AND  (@Category IS NULL OR p.Category = @Category)
            ORDER BY p.Name";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Search",   (object?)search   ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Category", (object?)category ?? DBNull.Value);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            products.Add(MapProduct(reader));

        return products;
    }

    // ── READ BY ID ────────────────────────────────────────────────────────────
    public Product? GetById(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        var sql = @"
            SELECT p.ProductId, p.Name, p.SKU, p.Description, p.Category,
                   p.UnitPrice, p.QuantityInStock, p.ReorderLevel,
                   p.SupplierId, s.Name AS SupplierName, p.IsActive, p.CreatedAt
            FROM   Products p
            LEFT JOIN Suppliers s ON p.SupplierId = s.SupplierId
            WHERE  p.ProductId = @Id";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapProduct(reader) : null;
    }

    // ── CREATE ────────────────────────────────────────────────────────────────
    public int Create(Product product)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        var sql = @"
            INSERT INTO Products (Name, SKU, Description, Category, UnitPrice,
                                  QuantityInStock, ReorderLevel, SupplierId, IsActive)
            VALUES (@Name, @SKU, @Description, @Category, @UnitPrice,
                    @Qty, @ReorderLevel, @SupplierId, 1);
            SELECT SCOPE_IDENTITY();";

        using var cmd = new SqlCommand(sql, conn);
        AddProductParams(cmd, product);

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    // ── UPDATE ────────────────────────────────────────────────────────────────
    public bool Update(Product product)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        var sql = @"
            UPDATE Products
            SET    Name           = @Name,
                   SKU            = @SKU,
                   Description    = @Description,
                   Category       = @Category,
                   UnitPrice      = @UnitPrice,
                   QuantityInStock= @Qty,
                   ReorderLevel   = @ReorderLevel,
                   SupplierId     = @SupplierId
            WHERE  ProductId = @ProductId";

        using var cmd = new SqlCommand(sql, conn);
        AddProductParams(cmd, product);
        cmd.Parameters.AddWithValue("@ProductId", product.ProductId);

        return cmd.ExecuteNonQuery() > 0;
    }

    // ── SOFT DELETE ───────────────────────────────────────────────────────────
    public bool Delete(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        using var cmd = new SqlCommand(
            "UPDATE Products SET IsActive = 0 WHERE ProductId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);

        return cmd.ExecuteNonQuery() > 0;
    }

    // ── CATEGORIES (for filter dropdown) ─────────────────────────────────────
    public List<string> GetCategories()
    {
        var list = new List<string>();

        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        using var cmd = new SqlCommand(
            "SELECT DISTINCT Category FROM Products WHERE IsActive = 1 AND Category IS NOT NULL ORDER BY Category",
            conn);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(reader.GetString(0));

        return list;
    }

    // ── HELPERS ───────────────────────────────────────────────────────────────
    private static Product MapProduct(SqlDataReader r) => new()
    {
        ProductId       = r.GetInt32(r.GetOrdinal("ProductId")),
        Name            = r.GetString(r.GetOrdinal("Name")),
        SKU             = r.GetString(r.GetOrdinal("SKU")),
        Description     = r.IsDBNull(r.GetOrdinal("Description"))  ? null : r.GetString(r.GetOrdinal("Description")),
        Category        = r.IsDBNull(r.GetOrdinal("Category"))     ? null : r.GetString(r.GetOrdinal("Category")),
        UnitPrice       = r.GetDecimal(r.GetOrdinal("UnitPrice")),
        QuantityInStock = r.GetInt32(r.GetOrdinal("QuantityInStock")),
        ReorderLevel    = r.GetInt32(r.GetOrdinal("ReorderLevel")),
        SupplierId      = r.IsDBNull(r.GetOrdinal("SupplierId"))   ? null : r.GetInt32(r.GetOrdinal("SupplierId")),
        SupplierName    = r.IsDBNull(r.GetOrdinal("SupplierName")) ? null : r.GetString(r.GetOrdinal("SupplierName")),
        IsActive        = r.GetBoolean(r.GetOrdinal("IsActive")),
        CreatedAt       = r.GetDateTime(r.GetOrdinal("CreatedAt"))
    };

    private static void AddProductParams(SqlCommand cmd, Product p)
    {
        cmd.Parameters.AddWithValue("@Name",        p.Name);
        cmd.Parameters.AddWithValue("@SKU",         p.SKU);
        cmd.Parameters.AddWithValue("@Description", (object?)p.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Category",    (object?)p.Category    ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@UnitPrice",   p.UnitPrice);
        cmd.Parameters.AddWithValue("@Qty",         p.QuantityInStock);
        cmd.Parameters.AddWithValue("@ReorderLevel",p.ReorderLevel);
        cmd.Parameters.AddWithValue("@SupplierId",  (object?)p.SupplierId  ?? DBNull.Value);
    }
}
