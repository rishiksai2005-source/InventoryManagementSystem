using Microsoft.Data.SqlClient;

namespace InventoryManagement.Data;

/// <summary>
/// Provides a configured SqlConnection using the app's connection string.
/// </summary>
public class DbHelper
{
    private readonly string _connectionString;

    public DbHelper(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    public SqlConnection GetConnection() => new SqlConnection(_connectionString);
}
