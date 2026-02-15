namespace TrueCode.CurrencyService.Domain.Entities;

/// <summary>
/// Сущность курс валюты.
/// </summary>
public class Currency
{
    /// <summary>
    /// Id(NumCode), так как код для каждой валюты уникальный, то его можно в качестве PK использовать.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Наименование валюты.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Курс валюты к рублю.
    /// </summary>
    public decimal Rate { get; set; }
}