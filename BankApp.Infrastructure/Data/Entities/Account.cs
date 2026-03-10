using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankApp.Infrastructure.Data.Entities
{
    [Table("Accounts")]
    public partial class Account
    {
        [Key]
        [Column("AccountID")]
        public int AccountId { get; set; }

        [Column("ClientID")]
        public int ClientId { get; set; }

        [StringLength(50)]
        public string? AccountNumber { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal Balance { get; set; }

        [StringLength(3)]
        public string Currency { get; set; } = "KGS"; 

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        [InverseProperty("FromAccount")]
        public virtual ICollection<Transaction>? SentTransactions { get; set; } = new List<Transaction>();

        [InverseProperty("ToAccount")]
        public virtual ICollection<Transaction>? ReceivedTransactions { get; set; } = new List<Transaction>();
    }
}