namespace TrueCode.CurrencyService.Infrastructure.Options;

/// <summary>
/// Настройки бд.
/// </summary>
/// <param name="ConnectionString">Строка подключения.</param>
/// <param name="RetryOnFailure">Количество попыток.</param>
/// <param name="TableSchema">Схема таблицы.</param>
public class DbOptions
{
    public string ConnectionString { get; set; }
    public int RetryOnFailure { get; set; }
    public string TableSchema  { get; set; }
}