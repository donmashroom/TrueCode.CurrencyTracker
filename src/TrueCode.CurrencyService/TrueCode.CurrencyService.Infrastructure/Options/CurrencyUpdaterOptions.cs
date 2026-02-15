namespace TrueCode.CurrencyService.Infrastructure.Options;

//public record CurrencyUpdaterOptions(int PeriodRunInMinutes, bool IsEnabled);
public class CurrencyUpdaterOptions
{
    public int PeriodRunInMinutes { get; set; }
    public bool IsEnabled { get; set; }
}