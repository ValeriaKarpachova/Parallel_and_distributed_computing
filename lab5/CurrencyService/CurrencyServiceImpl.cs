using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace CurrencyService
{
    public class CurrencyServiceImpl : ICurrencyService
    {
        private static readonly Dictionary<string, string> CurrencyNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "RUR", "Російський рубль" },
                { "UAH", "Українська гривня" },
                { "USD", "Долар США" }
            };

        private static readonly Dictionary<string, double> RatesToUSD =
            new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
            {
                { "USD", 1.0 },
                { "UAH", 41.5 },   
                { "RUR", 90.0 }    
            };

        public CurrencyServiceImpl()
        {
            Console.WriteLine("[CurrencyService] Служба валют запущена та очікує підключень...");
        }

        public string GetCurrencyFullName(string currencyCode)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
                return "Помилка: порожній код валюти.";

            string code = currencyCode.Trim().ToUpper();

            if (CurrencyNames.TryGetValue(code, out string fullName))
                return $"{code} ({fullName})";

            return $"Невідома валюта: {currencyCode}";
        }

        public string ExpandCurrenciesInText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "Помилка: порожній текст.";

            string result = Regex.Replace(
                text,
                @"\b(RUR|UAH|USD)\b",
                match =>
                {
                    string code = match.Value.ToUpper();
                    if (CurrencyNames.TryGetValue(code, out string fullName))
                        return $"{code} ({fullName})";
                    return match.Value;
                },
                RegexOptions.IgnoreCase
            );

            return result;
        }

        public string[] GetSupportedCurrencies()
        {
            var list = new List<string>();
            foreach (var kvp in CurrencyNames)
                list.Add($"{kvp.Key} — {kvp.Value}");
            return list.ToArray();
        }

        public string ConvertCurrency(double amount, string fromCurrency, string toCurrency)
        {
            if (!RatesToUSD.ContainsKey(fromCurrency))
                return $"Помилка: невідома валюта '{fromCurrency}'.";
            if (!RatesToUSD.ContainsKey(toCurrency))
                return $"Помилка: невідома валюта '{toCurrency}'.";

            double amountInUSD = amount / RatesToUSD[fromCurrency];
            double result = amountInUSD * RatesToUSD[toCurrency];

            string fromFull = CurrencyNames[fromCurrency.ToUpper()];
            string toFull = CurrencyNames[toCurrency.ToUpper()];

            return $"{amount:F2} {fromCurrency.ToUpper()} ({fromFull}) = " +
                   $"{result:F2} {toCurrency.ToUpper()} ({toFull})";
        }
    }
}
