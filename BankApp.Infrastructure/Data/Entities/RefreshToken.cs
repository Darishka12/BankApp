using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankApp.Infrastructure.Data.Entities  
{
    [Table("RefreshTokens")]
    public partial class RefreshToken
    {
        [Key]
        [Column("RefreshTokenID")]
        public int RefreshTokenId { get; set; }

        [Column("UserID")]
        public int UserId { get; set; }

        [StringLength(500)]
        public string? Token { get; set; }

        public DateTime Expires { get; set; }

        public DateTime Created { get; set; }

        public DateTime? Revoked { get; set; }

        [StringLength(500)]
        public string? ReplacedByToken { get; set; }

        [StringLength(500)]
        public string? ReasonRevoked { get; set; }

        public bool IsExpired => DateTime.UtcNow >= Expires;

        public bool IsRevoked => Revoked != null;

        public bool IsActive => !IsRevoked && !IsExpired;

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}