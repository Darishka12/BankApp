namespace BankApp.DTOs
{
    public class CreateDepositDto
    {
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
        public decimal InterestRate { get; set; }
        public int TermMonths { get; set; } // —рок в мес€цах
    }

    public class DepositDto
    {
        public int DepositId { get; set; }
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
        public decimal InterestRate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public decimal EarnedInterest { get; set; }
    }

    public class CloseDepositDto
    {
        public int DepositId { get; set; }
    }
}