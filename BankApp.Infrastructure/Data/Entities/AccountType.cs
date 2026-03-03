using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Infrastructure.Data.Entities;

public partial class AccountType
{
    [Key]
    [Column("TypeID")]
    public int TypeId { get; set; }

    [StringLength(50)]
    public string? TypeName { get; set; }

    public bool? IsInterestBearing { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? InterestRate { get; set; }

    [InverseProperty("Type")]
    public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();
}
