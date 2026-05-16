using InventoryManagement.Models;
using Microsoft.Data.SqlClient;

namespace InventoryManagement.Data;

public class UserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    // ── Authenticate ──────────────────────────────────────────────────────────
    public User? Authenticate(string username, string password)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        using var cmd = new SqlCommand(@"
            SELECT UserId, Username, PasswordHash, Role, CreatedAt
            FROM   Users
            WHERE  Username = @U AND PasswordHash = @P", conn);
        cmd.Parameters.AddWithValue("@U", username);
        cmd.Parameters.AddWithValue("@P", password);

        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new User
        {
            UserId       = r.GetInt32(0),
            Username     = r.GetString(1),
            PasswordHash = r.GetString(2),
            Role         = r.GetString(3),
            CreatedAt    = r.GetDateTime(4)
        };
    }

    // ── Get All Users (Admin) ─────────────────────────────────────────────────
    public List<User> GetAll()
    {
        var list = new List<User>();

        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        using var cmd = new SqlCommand(
            "SELECT UserId, Username, PasswordHash, Role, CreatedAt FROM Users ORDER BY CreatedAt DESC",
            conn);

        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new User
            {
                UserId       = r.GetInt32(0),
                Username     = r.GetString(1),
                PasswordHash = r.GetString(2),
                Role         = r.GetString(3),
                CreatedAt    = r.GetDateTime(4)
            });

        return list;
    }

    // ── Get By Username ───────────────────────────────────────────────────────
    public User? GetByUsername(string username)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        using var cmd = new SqlCommand(@"
            SELECT UserId, Username, PasswordHash, Role, CreatedAt,
                   SecurityQuestion, SecurityAnswer
            FROM   Users WHERE Username = @U", conn);
        cmd.Parameters.AddWithValue("@U", username);

        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new User
        {
            UserId           = r.GetInt32(0),
            Username         = r.GetString(1),
            PasswordHash     = r.GetString(2),
            Role             = r.GetString(3),
            CreatedAt        = r.GetDateTime(4),
            SecurityQuestion = r.IsDBNull(5) ? null : r.GetString(5),
            SecurityAnswer   = r.IsDBNull(6) ? null : r.GetString(6)
        };
    }

    // ── Change Username ───────────────────────────────────────────────────────
    public (bool success, string message) ChangeUsername(
        string currentUsername, string newUsername, string password)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        // Verify password
        using var checkCmd = new SqlCommand(
            "SELECT COUNT(*) FROM Users WHERE Username=@U AND PasswordHash=@P", conn);
        checkCmd.Parameters.AddWithValue("@U", currentUsername);
        checkCmd.Parameters.AddWithValue("@P", password);
        if ((int)checkCmd.ExecuteScalar()! == 0)
            return (false, "Current password is incorrect.");

        // Check new username not taken
        using var dupCmd = new SqlCommand(
            "SELECT COUNT(*) FROM Users WHERE Username=@N", conn);
        dupCmd.Parameters.AddWithValue("@N", newUsername);
        if ((int)dupCmd.ExecuteScalar()! > 0)
            return (false, "That username is already taken.");

        // Update
        using var updateCmd = new SqlCommand(
            "UPDATE Users SET Username=@N WHERE Username=@U", conn);
        updateCmd.Parameters.AddWithValue("@N", newUsername);
        updateCmd.Parameters.AddWithValue("@U", currentUsername);
        updateCmd.ExecuteNonQuery();

        return (true, "Username updated successfully.");
    }

    // ── Change Password ───────────────────────────────────────────────────────
    public (bool success, string message) ChangePassword(
        string username, string currentPassword, string newPassword)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        using var checkCmd = new SqlCommand(
            "SELECT COUNT(*) FROM Users WHERE Username=@U AND PasswordHash=@P", conn);
        checkCmd.Parameters.AddWithValue("@U", username);
        checkCmd.Parameters.AddWithValue("@P", currentPassword);
        if ((int)checkCmd.ExecuteScalar()! == 0)
            return (false, "Current password is incorrect.");

        using var updateCmd = new SqlCommand(
            "UPDATE Users SET PasswordHash=@N WHERE Username=@U", conn);
        updateCmd.Parameters.AddWithValue("@N", newPassword);
        updateCmd.Parameters.AddWithValue("@U", username);
        updateCmd.ExecuteNonQuery();

        return (true, "Password changed successfully.");
    }

    // ── Update Security Question ──────────────────────────────────────────────
    public bool UpdateSecurityQuestion(string username, string question, string answer)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        using var cmd = new SqlCommand(
            "UPDATE Users SET SecurityQuestion=@Q, SecurityAnswer=@A WHERE Username=@U", conn);
        cmd.Parameters.AddWithValue("@Q", question);
        cmd.Parameters.AddWithValue("@A", answer.Trim().ToLower());
        cmd.Parameters.AddWithValue("@U", username);

        return cmd.ExecuteNonQuery() > 0;
    }

    // ── Get Security Question ─────────────────────────────────────────────────
    public (bool found, string question) GetSecurityQuestion(string username)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        using var cmd = new SqlCommand(
            "SELECT SecurityQuestion FROM Users WHERE Username=@U", conn);
        cmd.Parameters.AddWithValue("@U", username);

        var result = cmd.ExecuteScalar();
        if (result == null || result == DBNull.Value || string.IsNullOrEmpty(result.ToString()))
            return (false, string.Empty);

        return (true, result.ToString()!);
    }

    // ── Verify Security Answer ────────────────────────────────────────────────
    public bool VerifySecurityAnswer(string username, string answer)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        using var cmd = new SqlCommand(
            "SELECT COUNT(*) FROM Users WHERE Username=@U AND LOWER(SecurityAnswer)=LOWER(@A)", conn);
        cmd.Parameters.AddWithValue("@U", username);
        cmd.Parameters.AddWithValue("@A", answer.Trim());

        return (int)cmd.ExecuteScalar()! > 0;
    }

    // ── Reset Password ────────────────────────────────────────────────────────
    public bool ResetPassword(string username, string newPassword)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        using var cmd = new SqlCommand(
            "UPDATE Users SET PasswordHash=@P WHERE Username=@U", conn);
        cmd.Parameters.AddWithValue("@P", newPassword);
        cmd.Parameters.AddWithValue("@U", username);

        return cmd.ExecuteNonQuery() > 0;
    }

    // ── Create User (Admin) ───────────────────────────────────────────────────
    public (bool success, string message) CreateUser(CreateUserViewModel model)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        // Check duplicate
        using var dupCmd = new SqlCommand(
            "SELECT COUNT(*) FROM Users WHERE Username=@U", conn);
        dupCmd.Parameters.AddWithValue("@U", model.Username);
        if ((int)dupCmd.ExecuteScalar()! > 0)
            return (false, "Username already exists.");

        using var cmd = new SqlCommand(@"
            INSERT INTO Users (Username, PasswordHash, Role, SecurityQuestion, SecurityAnswer)
            VALUES (@U, @P, @R, @Q, @A)", conn);
        cmd.Parameters.AddWithValue("@U", model.Username);
        cmd.Parameters.AddWithValue("@P", model.Password);
        cmd.Parameters.AddWithValue("@R", model.Role);
        cmd.Parameters.AddWithValue("@Q", (object?)model.SecurityQuestion ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@A", string.IsNullOrEmpty(model.SecurityAnswer)
            ? DBNull.Value : (object)model.SecurityAnswer.Trim().ToLower());
        cmd.ExecuteNonQuery();

        return (true, $"User '{model.Username}' created successfully.");
    }

    // ── Delete User (Admin) ───────────────────────────────────────────────────
    public (bool success, string message) DeleteUser(int userId, string currentAdminUsername)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        // Prevent self-delete
        using var checkCmd = new SqlCommand(
            "SELECT Username FROM Users WHERE UserId=@Id", conn);
        checkCmd.Parameters.AddWithValue("@Id", userId);
        var targetUsername = checkCmd.ExecuteScalar()?.ToString();

        if (targetUsername == currentAdminUsername)
            return (false, "You cannot delete your own account.");

        using var cmd = new SqlCommand("DELETE FROM Users WHERE UserId=@Id", conn);
        cmd.Parameters.AddWithValue("@Id", userId);
        cmd.ExecuteNonQuery();

        return (true, $"User '{targetUsername}' deleted.");
    }
}
