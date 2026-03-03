using System;
using System.Collections.Generic;

namespace BankApp.API.Data.Entities;

public partial class AccountType
{
    public int TypeId { get; set; }

    public string? TypeName { get; set; }

    public bool? IsInterestBearing { get; set; }

    public decimal? InterestRate { get; set; }

    public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();
}
