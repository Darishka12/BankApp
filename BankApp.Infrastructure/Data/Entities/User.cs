using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankApp.Infrastructure.Data.Entities
{
    [Table("Users")]
    public partial class User
    {
        [Key]
        [Column("UserID")]
        public int UserId { get; set; }

        [Column("ClientID")]
        public int? ClientId { get; set; }

        [StringLength(50)]
        public string? Login { get; set; }

        [StringLength(50)]
        public string? Role { get; set; }

        // ← ДОБАВЬТЕ ЭТО:
        [StringLength(255)]
        public string? Password { get; set; }

        [ForeignKey("ClientId")]
        public virtual Client? Client { get; set; }
    }
}