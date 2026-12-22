using System.Globalization;

namespace SimpleAuctions.Rules;

public static class BidRules
{
    public static string? Validate(decimal amount, decimal startPrice, decimal? highestAmount)
    {
        if (amount <= 0 || amount > 9999999999.99m) return "Amount must be greater than zero and within the supported range.";
        if (decimal.Round(amount, 2) != amount)
            return "Amount must have at most two decimal places.";
        decimal minimum = highestAmount ?? startPrice;
        if (amount <= minimum) return $"Amount must be greater than the current price ({minimum.ToString("0.00", CultureInfo.InvariantCulture)}).";
        return null;
    }
}
// The mutation on the (amount < minimum) to see if it did the rigth catch from the testing environment. 
