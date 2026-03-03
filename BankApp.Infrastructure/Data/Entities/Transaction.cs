using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankApp.Infrastructure.Data.Entities
{
    [Table("Transactions")]
    public partial class Transaction
    {
        [Key]
        [Column("TransactionID")]
        public int TransactionId { get; set; }

        [Column("FromAccountID")]
        public int? FromAccountId { get; set; }

        [Column("ToAccountID")]
        public int? ToAccountId { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal Amount { get; set; }

        public DateTime? TransactionDate { get; set; }

        [StringLength(100)]
        public string? TransactionType { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [ForeignKey("FromAccountId")]
        public virtual Account? FromAccount { get; set; }

        [ForeignKey("ToAccountId")]
        public virtual Account? ToAccount { get; set; }
    }
}