// using SimpleAuctions.Tests.Infrastructure;

// namespace SimpleAuctions.Tests;

// public class ApiTests : IClassFixture<ApiFactory>
// {
//     private readonly HttpClient _client;

//     public ApiTests(ApiFactory factory)
//     {
//         _client = factory.CreateClient();
//     }

//     [Fact]
// public async Task GetAuctions_ReturnsSuccessStatusCode()
// {
//     // Act
//     var response = await _client.GetAsync("/api/auctions");

//     // Assert
//     Assert.True(response.IsSuccessStatusCode);
// }
// }