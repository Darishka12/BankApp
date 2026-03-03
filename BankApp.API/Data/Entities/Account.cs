using System;
using System.Collections.Generic;

namespace BankApp.API.Data.Entities;

public partial class Account
{
    public int AccountId { get; set; }

    public string? AccountNumber { get; set; }

    public int? ClientId { get; set; }

    public decimal? Balance { get; set; }

    public string? Currency { get; set; }

    public byte? Status { get; set; }

    public int? TypeId { get; set; }

    public virtual AccountType? Type { get; set; }
}
