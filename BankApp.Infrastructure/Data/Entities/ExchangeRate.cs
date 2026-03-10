using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankApp.Infrastructure.Data.Entities
{
    [Table("ExchangeRates")]
    public partial class ExchangeRate
    {
        [Key]
        [Column("ExchangeRateID")]
        public int ExchangeRateId { get; set; }

        [StringLength(3)]
        public string? FromCurrency { get; set; }  // ← ДОБАВЛЕНО ?

        [StringLength(3)]
        public string? ToCurrency { get; set; }  // ← ДОБАВЛЕНО ?

        [Column(TypeName = "decimal(18, 6)")]
        public decimal Rate { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}