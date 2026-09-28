namespace Cart.Application.Common.Options;

public sealed class CartOptions
{
    public const string SectionName = "Cart";

    public int ExpirationMinutes { get; set; } = 30;
    public int CleanupIntervalSeconds { get; set; } = 60;
}
