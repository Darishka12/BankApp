using System;
using System.Collections.Generic;

namespace BankApp.API.Data.Entities;

public partial class User
{
    public int UserId { get; set; }

    public int? ClientId { get; set; }

    public string? Login { get; set; }

    public byte[]? PasswordHash { get; set; }

    public DateTime? LastLogin { get; set; }

    public virtual Client? Client { get; set; }
}
