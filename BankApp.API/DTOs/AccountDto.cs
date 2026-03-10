namespace BankApp.DTOs
{
    public class AccountDto
    {
        public int AccountId { get; set; }
        public int ClientId { get; set; }
        public string? AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public string? Currency { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public class CreateAccountDto
    {
        public string? AccountNumber { get; set; }
        public string? Currency { get; set; } = "KGS";
    }
}