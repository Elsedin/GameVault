namespace Market.Application.Modules.Sales.CartItems;

internal static class CartItemRules
{
    public const int MinQuantity = 1;
    public const int MaxQuantity = 999;

    public static int RequireUserId(IAppCurrentUser currentUser)
    {
        return currentUser.UserId
            ?? throw new MarketUnauthorizedException("User is not signed in.");
    }

    public static decimal LineTotal(decimal unitPrice, int quantity)
    {
        return Math.Round(unitPrice * quantity, 2, MidpointRounding.AwayFromZero);
    }
}
