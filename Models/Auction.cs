namespace SimpleAuctions.Models;

public record Auction(int Id, string Name, string Description, string Category, decimal StartPrice,
    DateTimeOffset StartTime, DateTimeOffset EndTime, string Status, int SellerId);
