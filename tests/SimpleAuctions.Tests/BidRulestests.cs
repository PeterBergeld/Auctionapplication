using SimpleAuctions.Rules;

namespace SimpleAuctions.Tests;

public class BidRulesTests
{
    [Fact]
    public void Validate_WhenBidisHigherThanStartPrice_ReturnsNull()

    {
        // Arrange
        decimal amount = 150;
        decimal startPrice = 100;
        decimal? highestAmount = null;


        // Act
        var result = BidRules.Validate(amount, startPrice, highestAmount);


        //Assert
        Assert.Null(result); 
    }
    [Fact]
public void Validate_WhenBidIsLowerThanStartPrice_ReturnsError()
{
    // Arrange
    decimal amount = 80;
    decimal startPrice = 100;
    decimal? highestAmount = null;

    // Act
    var result = BidRules.Validate(amount, startPrice, highestAmount);

    // Assert
    //Assert.NotNull(result);
    Assert.Equal(
    "Amount must be greater than the current price (100.00).",
    result); //  a more precis error handeling
}
[Theory]
[InlineData(0)]
[InlineData(-10)]
[InlineData(-100)]
[InlineData(-0.01)]
[InlineData(-10.50)]
[InlineData(-100.99)] // the minus negative with decimal should be added too , bloody bloody!
public void Validate_WhenBidIsZeroOrNegative_ReturnsError(decimal amount)
{
    // Arrange
    decimal startPrice = 100;
    decimal? highestAmount = null;

    // Act
    var result = BidRules.Validate(amount, startPrice, highestAmount);

    // Assert
    Assert.NotNull(result);
}
[Theory]
[InlineData(100.123)]
[InlineData(100.999)]
[InlineData(50.555)]
public void Validate_WhenAmountHasMoreThanTwoDecimalPlaces_ReturnsError(decimal amount)
{
    // Arrange
    decimal startPrice = 10;
    decimal? highestAmount = null;

    // Act
    var result = BidRules.Validate(amount, startPrice, highestAmount);

    // Assert
    Assert.NotNull(result);
}
[Theory]
[InlineData(150.0, null)]
[InlineData(201.0, 200.0)]
public void Validate_WhenBidIsHigherThanCurrentPrice_ReturnsNull(
    double amount,
    double? highestAmount)
{
    // Arrange
    decimal startPrice = 100m;
    decimal bidAmount = (decimal)amount;

    decimal? currentHighest = highestAmount.HasValue
        ? (decimal)highestAmount.Value
        : null;

    // Act
    var result = BidRules.Validate(
        bidAmount,
        startPrice,
        currentHighest);

    // Assert
    Assert.Null(result);
    
}
[Theory]
[InlineData(100.0, null)]
[InlineData(200.0, 200.0)]
public void Validate_WhenBidEqualsCurrentPrice_ReturnsError(
    double amount,
    double? highestAmount)
{
    // Arrange
    decimal startPrice = 100m;
    decimal bidAmount = (decimal)amount;

    decimal? currentHighest = highestAmount.HasValue
        ? (decimal)highestAmount.Value
        : null;

    // Act
    var result = BidRules.Validate(
        bidAmount,
        startPrice,
        currentHighest);

    // Assert
    Assert.NotNull(result);
}
[Theory]
[InlineData(10000000000.0)]
[InlineData(15000000000.0)]
[InlineData(99999999999.0)]
public void Validate_WhenAmountExceedsMaximum_ReturnsError(double amount)
{
    // Arrange
    decimal bidAmount = (decimal)amount;
    decimal startPrice = 100m;
    decimal? highestAmount = null;

    // Act
    var result = BidRules.Validate(bidAmount, startPrice, highestAmount);

    // Assert
    Assert.NotNull(result);
}

[Fact]
public void Validate_WhenAmountEqualsMaximum_ReturnsNull()
{
    // Arrange
    decimal amount = 9999999999.99m;
    decimal startPrice = 100m;
    decimal? highestAmount = null;

    // Act
    var result = BidRules.Validate(amount, startPrice, highestAmount);

    // Assert
    Assert.Null(result);
}
[Fact]
public void Validate_WhenBidIsLowerThanStartPrice_ReturnsCorrectErrorMessage()
{
    // Arrange
    decimal amount = 80m;
    decimal startPrice = 100m;
    decimal? highestAmount = null;

    // Act
    var result = BidRules.Validate(amount, startPrice, highestAmount);

    // Assert
    Assert.Equal(
        "Amount must be greater than the current price (100.00).",
        result);
}
[Theory]
[InlineData(100.50)]
[InlineData(100.99)]
[InlineData(150.25)]
public void Validate_WhenAmountHasTwoDecimalPlaces_ReturnsNull(double amount)
{
    // Arrange
    decimal bidAmount = (decimal)amount;
    decimal startPrice = 10m;
    decimal? highestAmount = null;

    // Act
    var result = BidRules.Validate(bidAmount, startPrice, highestAmount);

    // Assert
    Assert.Null(result);
}
[Theory]
[InlineData(100.01, null)]
[InlineData(200.01, 200.00)]
public void Validate_WhenBidIsOneCentAboveCurrentPrice_ReturnsNull(
    double amount,
    double? highestAmount)
{
    // Arrange
    decimal bidAmount = (decimal)amount;
    decimal startPrice = 100m;

    decimal? currentHighest = highestAmount.HasValue
        ? (decimal)highestAmount.Value
        : null;

    // Act
    var result = BidRules.Validate(
        bidAmount,
        startPrice,
        currentHighest);

    // Assert
    Assert.Null(result);
}
[Fact]
public void Validate_WhenHighestBidExists_UsesHighestBidInsteadOfStartPrice()
{
    // Arrange
    decimal amount = 150m;
    decimal startPrice = 100m;
    decimal? highestAmount = 200m;

    // Act
    var result = BidRules.Validate(amount, startPrice, highestAmount);

    // Assert
    Assert.NotNull(result);
}
}
