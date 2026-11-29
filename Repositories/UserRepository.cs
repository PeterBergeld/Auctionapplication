using MySqlConnector;
using SimpleAuctions.Models;

namespace SimpleAuctions.Repositories;

public class UserRepository(IConfiguration configuration)
{
    private readonly string connectionString = configuration.GetConnectionString("AuctionDatabase")
        ?? throw new InvalidOperationException("Missing ConnectionStrings:AuctionDatabase.");

    public async Task<User?> GetByLogin(string login)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand("SELECT id, username, email, password_hash, is_admin FROM users WHERE username = @login OR email = @login LIMIT 1;", connection);
        command.Parameters.AddWithValue("@login", login);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadUser(reader) : null;
    }

    public async Task<User?> GetById(int id)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand("SELECT id, username, email, password_hash, is_admin FROM users WHERE id = @id;", connection);
        command.Parameters.AddWithValue("@id", id);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadUser(reader) : null;
    }

    public async Task<User> Create(string username, string email, string passwordHash)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand("INSERT INTO users (username, email, password_hash) VALUES (@username, @email, @password);", connection);
        command.Parameters.AddWithValue("@username", username);
        command.Parameters.AddWithValue("@email", email);
        command.Parameters.AddWithValue("@password", passwordHash);
        await command.ExecuteNonQueryAsync();
        return new User(checked((int)command.LastInsertedId), email, passwordHash, username, false);
    }

    private static User ReadUser(MySqlDataReader reader) => new(reader.GetInt32("id"), reader.GetString("email"),
        reader.GetString("password_hash"), reader.IsDBNull(reader.GetOrdinal("username")) ? null : reader.GetString("username"),
        reader.GetBoolean("is_admin"));
}
