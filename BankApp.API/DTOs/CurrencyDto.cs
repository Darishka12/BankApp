namespace BankApp.DTOs
{

    public class ConvertCurrencyDto
    {
        public decimal Amount { get; set; }
        public string FromCurrency { get; set; }
        public string ToCurrency { get; set; }
    }

    public class ExchangeRateDto
    {
        public string FromCurrency { get; set; }
        public string ToCurrency { get; set; }
        public decimal Rate { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}