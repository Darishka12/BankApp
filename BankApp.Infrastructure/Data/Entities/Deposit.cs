using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankApp.Infrastructure.Data.Entities  // ← Правильный namespace!
{
    [Table("Deposits")]
    public partial class Deposit
    {
        [Key]
        [Column("DepositID")]
        public int DepositId { get; set; }

        [Column("AccountID")]
        public int AccountId { get; set; }

        [Column("Amount")]
        public decimal Amount { get; set; }

        [Column("InterestRate")]
        public decimal InterestRate { get; set; }

        [Column("StartDate")]
        public DateTime StartDate { get; set; }

        [Column("EndDate")]
        public DateTime EndDate { get; set; }

        [Column("Status")]
        public string? Status { get; set; } = "Active";  // ← string? с ?

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("AccountId")]
        public virtual Account? Account { get; set; }
    }
}