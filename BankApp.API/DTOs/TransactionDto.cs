namespace BankApp.DTOs
{
    public class TransactionDto
    {
        public int TransactionId { get; set; }
        public int? FromAccountId { get; set; }
        public int? ToAccountId { get; set; }
        public decimal Amount { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string? TransactionType { get; set; }
        public string? Description { get; set; }

        public string? FromAccountCurrency { get; set; }
        public string? ToAccountCurrency { get; set; }
    }

    public class TransferDto
    {
  
        public int FromAccountId { get; set; }
        public int ToAccountId { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }

    public class DepositTransactionDto
    {
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }

    public class WithdrawTransactionDto
    {
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }
}