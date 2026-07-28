using System.ComponentModel;
using ModelContextProtocol.Server;

namespace OrderManager.MCP;

[McpServerToolType]
public static class DiscountTools
{
    [McpServerTool(Name = "get_discount_rules")]
    [Description("Returns the discount rules for the OrderManager system, including tier-based discounts, order value thresholds, and active promotional codes. Use this tool whenever you need to know how discounts are calculated, what customer tiers exist, or what promotional codes are currently active.")]
    public static string GetDiscountRules()
    {
        return """
            Discount Tiers (base discount):
            - Bronze: 0% base discount
            - Silver: 5% base discount (requires 5+ previous orders)
            - Gold: 10% base discount (requires 20+ previous orders)

            Order Value Bonuses (added to base discount):
            - Orders over $200: +2%
            - Orders over $500: +5%

            Active Promotional Codes:
            - WELCOME10: 10% off first order (new customers only)
            - SUMMER2025: 15% off orders over $100 (expires Aug 31)
            """;
    }

    [McpServerTool(Name = "calculate_discount")]
    [Description("Calculates the applicable discount percentage and final price for a given customer tier and order value. Provide the customer tier (bronze, silver, or gold, case-insensitive) and the order value in dollars. Use this tool whenever you need to determine how much discount a specific order qualifies for or what the final price after discount will be.")]
    public static string CalculateDiscount(string customerTier, double orderValue)
    {
        decimal orderValueDecimal = (decimal)orderValue;

        int baseDiscount = customerTier.ToLowerInvariant() switch
        {
            "bronze" => 0,
            "silver" => 5,
            "gold" => 10,
            _ => 0
        };

        int valueBonus = orderValueDecimal > 500
            ? 5
            : orderValueDecimal > 200
                ? 2
                : 0;

        int totalDiscount = baseDiscount + valueBonus;
        decimal discountAmount = orderValueDecimal * totalDiscount / 100m;
        decimal finalPrice = orderValueDecimal - discountAmount;

        return $"""
            Customer Tier: {customerTier}
            Order Value: {orderValueDecimal:C}
            Base Discount: {baseDiscount}%
            Value Bonus: {valueBonus}%
            Total Discount: {totalDiscount}%
            Discount Amount: {discountAmount:C}
            Final Price: {finalPrice:C}
            """;
    }
}
