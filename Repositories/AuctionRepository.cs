using MySqlConnector;
using SimpleAuctions.Models;

namespace SimpleAuctions.Repositories;

public class AuctionRepository(IConfiguration configuration)
{
    private readonly string connectionString = configuration.GetConnectionString("AuctionDatabase")
        ?? throw new InvalidOperationException("Missing ConnectionStrings:AuctionDatabase.");

    private const string Columns = "id, name, description, category, start_price, start_time, end_time, status, seller_id";
    private const string Select = "SELECT id, name, description, category, start_price, start_time, end_time, IF(status='cancelled','cancelled',IF(UTC_TIMESTAMP(6) < start_time,'scheduled',IF(UTC_TIMESTAMP(6) >= end_time,'ended','active'))) AS status, seller_id FROM auctions";

    public async Task<List<Auction>> GetAll(string? category, string? status, string? sort)
    {
        string order = sort?.ToLowerInvariant() switch
        {
            "ending" => "end_time ASC, id DESC", "newest" => "id DESC", "price_asc" => "start_price ASC, id DESC",
            "price_desc" => "start_price DESC, id DESC", "status" => "status ASC, end_time ASC, id DESC",
            _ => "start_time DESC, id DESC"
        };
        string filter = " WHERE (@category IS NULL OR category=@category) AND (@status IS NULL OR (@status='active' AND status='active' AND start_time<=UTC_TIMESTAMP(6) AND end_time>UTC_TIMESTAMP(6)) OR (@status='ended' AND (status='cancelled' OR end_time<=UTC_TIMESTAMP(6))) OR (@status='scheduled' AND start_time>UTC_TIMESTAMP(6)))";
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand($"{Select}{filter} ORDER BY {order};", connection);
        command.Parameters.AddWithValue("@category", (object?)category ?? DBNull.Value);
        command.Parameters.AddWithValue("@status", (object?)status ?? DBNull.Value);
        await using var reader = await command.ExecuteReaderAsync();
        List<Auction> result = [];
        while (await reader.ReadAsync()) result.Add(ReadAuction(reader));
        return result;
    }

    public async Task<List<Auction>> GetForUser(int userId, bool bids)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string sql = bids
            ? $"{Select} JOIN (SELECT DISTINCT auction_id FROM bids WHERE buyer_id=@user) b ON b.auction_id=auctions.id ORDER BY end_time DESC;"
            : $"{Select} WHERE seller_id=@user ORDER BY start_time DESC;";
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@user", userId);
        await using var reader = await command.ExecuteReaderAsync();
        List<Auction> result = [];
        while (await reader.ReadAsync()) result.Add(ReadAuction(reader));
        return result;
    }

    public async Task<Auction?> GetById(int id)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand($"{Select} WHERE id=@id;", connection);
        command.Parameters.AddWithValue("@id", id);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadAuction(reader) : null;
    }

    public async Task<Auction> Create(string name, string description, string category, decimal startPrice,
        DateTimeOffset startTime, DateTimeOffset endTime, int sellerId)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand("INSERT INTO auctions (name, description, category, start_price, start_time, end_time, seller_id) VALUES (@name,@description,@category,@price,@start,@end,@seller);", connection);
        command.Parameters.AddWithValue("@name", name);
        command.Parameters.AddWithValue("@description", description);
        command.Parameters.AddWithValue("@category", category);
        command.Parameters.AddWithValue("@price", startPrice);
        command.Parameters.AddWithValue("@start", startTime.UtcDateTime);
        command.Parameters.AddWithValue("@end", endTime.UtcDateTime);
        command.Parameters.AddWithValue("@seller", sellerId);
        await command.ExecuteNonQueryAsync();
        return new Auction(checked((int)command.LastInsertedId), name, description, category, startPrice,
            startTime.ToUniversalTime(), endTime.ToUniversalTime(), startTime > DateTimeOffset.UtcNow ? "scheduled" : "active", sellerId);
    }

    public async Task<bool> Cancel(int id)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand("UPDATE auctions SET status='cancelled' WHERE id=@id AND end_time>UTC_TIMESTAMP(6) AND status<>'cancelled';", connection);
        command.Parameters.AddWithValue("@id", id);
        return await command.ExecuteNonQueryAsync() > 0;
    }

    private static Auction ReadAuction(MySqlDataReader reader) => new(reader.GetInt32("id"), reader.GetString("name"),
        reader.GetString("description"), reader.GetString("category"), reader.GetDecimal("start_price"), Utc(reader, "start_time"),
        Utc(reader, "end_time"), reader.GetString("status"), reader.GetInt32("seller_id"));

    private static DateTimeOffset Utc(MySqlDataReader reader, string column) =>
        new(DateTime.SpecifyKind(reader.GetDateTime(column), DateTimeKind.Utc));
}
