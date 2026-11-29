namespace SimpleAuctions.DTOs;

public record CreateAuctionDto(string Name, string Description, string Category, decimal StartPrice,
    DateTimeOffset StartTime, DateTimeOffset EndTime);
