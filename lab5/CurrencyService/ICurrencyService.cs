using System.ServiceModel;

namespace CurrencyService
{
    [ServiceContract]
    public interface ICurrencyService
    {
        [OperationContract]
        string GetCurrencyFullName(string currencyCode);

        [OperationContract]
        string ExpandCurrenciesInText(string text);

        [OperationContract]
        string[] GetSupportedCurrencies();

        [OperationContract]
        string ConvertCurrency(double amount, string fromCurrency, string toCurrency);
    }
}
