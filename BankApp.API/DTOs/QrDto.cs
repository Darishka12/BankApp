namespace BankApp.DTOs
{
    public class GenerateQrDto
    {
        public int AccountId { get; set; }
        public decimal? Amount { get; set; } // Опциональная сумма
    }

    public class QrPaymentDto
    {
        public string QrData { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
    }
}