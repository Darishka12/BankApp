using System;
using System.Collections.Generic;

namespace BankApp.API.Data.Entities;

public partial class Client
{
    public int ClientId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? MiddleName { get; set; }

    public string? PassportNum { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
