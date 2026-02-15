namespace TrueCode.CurrencyService.Infrastructure.Options;

public class UserServiceOptions
{
    public string BaseUrl { get; set; }
    public int TimeoutSeconds { get; set; }
    public int RetryCount { get; set; }
}