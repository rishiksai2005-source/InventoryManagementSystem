using InventoryManagement.Models;
using Microsoft.Data.SqlClient;

namespace InventoryManagement.Data;

public class SupplierRepository
{
    private readonly string _connectionString;

    public SupplierRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public List<Supplier> GetAll(string? search = null)
    {
        var list = new List<Supplier>();

        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        var sql = @"
            SELECT s.SupplierId, s.Name, s.ContactPerson, s.Email, s.Phone,
                   s.Address, s.IsActive, s.CreatedAt,
                   COUNT(p.ProductId) AS ProductCount
            FROM   Suppliers s
            LEFT JOIN Products p ON p.SupplierId = s.SupplierId AND p.IsActive = 1
            WHERE  s.IsActive = 1
              AND  (@Search IS NULL OR s.Name LIKE '%' + @Search + '%')
            GROUP BY s.SupplierId, s.Name, s.ContactPerson, s.Email, s.Phone,
                     s.Address, s.IsActive, s.CreatedAt
            ORDER BY s.Name";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Search", (object?)search ?? DBNull.Value);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(MapSupplier(reader));

        return list;
    }

    public Supplier? GetById(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        var sql = @"
            SELECT s.SupplierId, s.Name, s.ContactPerson, s.Email, s.Phone,
                   s.Address, s.IsActive, s.CreatedAt,
                   COUNT(p.ProductId) AS ProductCount
            FROM   Suppliers s
            LEFT JOIN Products p ON p.SupplierId = s.SupplierId AND p.IsActive = 1
            WHERE  s.SupplierId = @Id
            GROUP BY s.SupplierId, s.Name, s.ContactPerson, s.Email, s.Phone,
                     s.Address, s.IsActive, s.CreatedAt";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapSupplier(reader) : null;
    }

    public int Create(Supplier supplier)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        var sql = @"
            INSERT INTO Suppliers (Name, ContactPerson, Email, Phone, Address, IsActive)
            VALUES (@Name, @ContactPerson, @Email, @Phone, @Address, 1);
            SELECT SCOPE_IDENTITY();";

        using var cmd = new SqlCommand(sql, conn);
        AddParams(cmd, supplier);

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public bool Update(Supplier supplier)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        var sql = @"
            UPDATE Suppliers
            SET    Name          = @Name,
                   ContactPerson = @ContactPerson,
                   Email         = @Email,
                   Phone         = @Phone,
                   Address       = @Address
            WHERE  SupplierId = @SupplierId";

        using var cmd = new SqlCommand(sql, conn);
        AddParams(cmd, supplier);
        cmd.Parameters.AddWithValue("@SupplierId", supplier.SupplierId);

        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Delete(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        using var cmd = new SqlCommand(
            "UPDATE Suppliers SET IsActive = 0 WHERE SupplierId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);

        return cmd.ExecuteNonQuery() > 0;
    }

    // For dropdowns
    public List<Supplier> GetActiveList()
    {
        var list = new List<Supplier>();

        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        using var cmd = new SqlCommand(
            "SELECT SupplierId, Name, ContactPerson, Email, Phone, Address, IsActive, CreatedAt, 0 AS ProductCount FROM Suppliers WHERE IsActive = 1 ORDER BY Name",
            conn);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(MapSupplier(reader));

        return list;
    }

    private static Supplier MapSupplier(SqlDataReader r) => new()
    {
        SupplierId    = r.GetInt32(r.GetOrdinal("SupplierId")),
        Name          = r.GetString(r.GetOrdinal("Name")),
        ContactPerson = r.IsDBNull(r.GetOrdinal("ContactPerson")) ? null : r.GetString(r.GetOrdinal("ContactPerson")),
        Email         = r.IsDBNull(r.GetOrdinal("Email"))         ? null : r.GetString(r.GetOrdinal("Email")),
        Phone         = r.IsDBNull(r.GetOrdinal("Phone"))         ? null : r.GetString(r.GetOrdinal("Phone")),
        Address       = r.IsDBNull(r.GetOrdinal("Address"))       ? null : r.GetString(r.GetOrdinal("Address")),
        IsActive      = r.GetBoolean(r.GetOrdinal("IsActive")),
        CreatedAt     = r.GetDateTime(r.GetOrdinal("CreatedAt")),
        ProductCount  = r.GetInt32(r.GetOrdinal("ProductCount"))
    };

    private static void AddParams(SqlCommand cmd, Supplier s)
    {
        cmd.Parameters.AddWithValue("@Name",          s.Name);
        cmd.Parameters.AddWithValue("@ContactPerson", (object?)s.ContactPerson ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Email",         (object?)s.Email         ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Phone",         (object?)s.Phone         ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Address",       (object?)s.Address       ?? DBNull.Value);
    }
}
