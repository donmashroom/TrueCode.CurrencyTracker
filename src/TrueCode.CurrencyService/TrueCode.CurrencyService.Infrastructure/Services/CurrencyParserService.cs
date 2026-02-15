using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using TrueCode.CurrencyService.Domain.Entities;
using TrueCode.CurrencyService.Infrastructure.Helpers;

namespace TrueCode.CurrencyService.Infrastructure.Services;

public class CurrencyParserService : ICurrencyParserService
{
    private readonly ILogger<CurrencyParserService> _logger;

    public CurrencyParserService(ILogger<CurrencyParserService> logger)
    {
        _logger = logger;
    }

    public IReadOnlyCollection<Currency> Parse(string xmlContent)
    {
        var serializer = new XmlSerializer(typeof(CbrValCurs));
        using var reader = new StringReader(xmlContent);
            
        if (serializer.Deserialize(reader) is not CbrValCurs result)
        {
            _logger.LogError("Ошибка парсинга строки.");
            return [];
        }

        _logger.LogInformation("Распарсили {Count} курсов валют.", result.Valutes.Count);

        var currencies = result.Valutes
            .Select(c => new Currency()
            {
                Id = int.Parse(c.NumCode),
                Name = c.CharCode,
                Rate = NumberHelper.Parse(c.VunitRate)
            });

        return currencies.ToList();
    }

    [XmlRoot("ValCurs")]
    public class CbrValCurs
    {
        [XmlAttribute("Date")]
        public string Date { get; set; } = string.Empty;

        [XmlElement("Valute")]
        public List<CbrValute> Valutes { get; set; } = new();
    }

    public class CbrValute
    {
        [XmlAttribute("ID")]
        public string Id { get; set; } = string.Empty;

        [XmlElement("NumCode")]
        public string NumCode { get; set; } = string.Empty;

        [XmlElement("CharCode")]
        public string CharCode { get; set; } = string.Empty;

        [XmlElement("Nominal")]
        public string Nominal { get; set; } = string.Empty;

        [XmlElement("Name")]
        public string Name { get; set; } = string.Empty;

        [XmlElement("Value")]
        public string Value { get; set; } = string.Empty;

        [XmlElement("VunitRate")]
        public string VunitRate { get; set; } = string.Empty;
    }
}