using SimpleAuctions.DTOs;
using SimpleAuctions.Repositories;

namespace SimpleAuctions.Endpoints;

public static class AuctionEndpoints
{
    public static void MapAuctionEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auctions");
        group.MapGet("", async (AuctionRepository repository, string? category, string? status, string? sort) =>
        {
            if (status is not null && status is not ("active" or "ended" or "scheduled" or "cancelled"))
                return Results.BadRequest(new { message = "Status must be active, ended, scheduled, or cancelled." });
            var auctions = await repository.GetAll(category, status, sort);
            return Results.Ok(auctions);
        });
        group.MapGet("/mine", async (HttpContext context, AuctionRepository repository) =>
        {
            int? userId = context.Session.GetInt32("UserId");
            return userId is null ? Results.Unauthorized() : Results.Ok(await repository.GetForUser(userId.Value, false));
        });
        group.MapGet("/bid-on", async (HttpContext context, AuctionRepository repository) =>
        {
            int? userId = context.Session.GetInt32("UserId");
            return userId is null ? Results.Unauthorized() : Results.Ok(await repository.GetForUser(userId.Value, true));
        });
        group.MapGet("/{id:int}", async (int id, AuctionRepository auctions, BidRepository bids) =>
        {
            var auction = await auctions.GetById(id);
            if (auction is null) return Results.NotFound();
            var history = await bids.GetByAuction(id);
            bool ended = auction.Status is "ended" or "cancelled";
            var highest = history.FirstOrDefault();
            return Results.Ok(new
            {
                auction.Id, auction.Name, auction.Description, auction.Category, auction.StartPrice,
                auction.StartTime, auction.EndTime, auction.Status, auction.SellerId,
                ended, currentPrice = highest?.Amount ?? auction.StartPrice,
                winnerId = ended ? highest?.BuyerId : null, bids = history
            });
        });
        group.MapPost("", async (CreateAuctionDto data, HttpContext context, AuctionRepository repository) =>
        {
            int? sellerId = context.Session.GetInt32("UserId");
            if (sellerId is null) return Results.Unauthorized();
            var now = DateTimeOffset.UtcNow;
            string name = data.Name?.Trim() ?? "";
            string description = data.Description?.Trim() ?? "";
            string category = data.Category?.Trim() ?? "";
            if (name.Length is 0 or > 200 || description.Length > 5000 || category.Length is 0 or > 100
                || data.StartPrice < 0 || data.StartPrice > 9999999999.99m || decimal.Round(data.StartPrice, 2) != data.StartPrice
                || data.StartTime < now.AddMinutes(-1) || data.EndTime <= data.StartTime)
                return Results.BadRequest(new { message = "Provide a name (1–200), description (max 5000), category (1–100), valid start price, startTime, and later endTime." });
            var auction = await repository.Create(name, description, category, data.StartPrice, data.StartTime, data.EndTime, sellerId.Value);
            return Results.Created($"/api/auctions/{auction.Id}", auction);
        });
        group.MapPost("/{id:int}/cancel", async (int id, HttpContext context, UserRepository users, AuctionRepository auctions) =>
        {
            int? userId = context.Session.GetInt32("UserId");
            if (userId is null) return Results.Unauthorized();
            var user = await users.GetById(userId.Value);
            if (user?.IsAdmin != true) return Results.StatusCode(403);
            return await auctions.Cancel(id) ? Results.NoContent() : Results.NotFound();
        });
    }
}
