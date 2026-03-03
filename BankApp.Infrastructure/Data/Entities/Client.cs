using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Infrastructure.Data.Entities
{
    public partial class Client
    {
        [Key]
        [Column("ClientID")]
        public int ClientId { get; set; }

        [StringLength(50)]
        public string? FirstName { get; set; }

        [StringLength(50)]
        public string? LastName { get; set; }

        [StringLength(50)]
        public string? MiddleName { get; set; }

        [StringLength(20)]
        public string? PassportNum { get; set; }

        [StringLength(15)]
        public string? Phone { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        // ← ДОБАВЬТЕ ЭТУ СТРОКУ:
        public virtual ICollection<User>? Users { get; set; } = new List<User>();

       // [InverseProperty("Client")]
        public virtual ICollection<Account>? Accounts { get; set; } = new List<Account>();
    }
}