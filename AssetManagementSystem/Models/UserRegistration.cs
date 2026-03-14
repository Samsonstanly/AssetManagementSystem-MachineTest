using System;
using System.Collections.Generic;

namespace AssetManagementSystem.Models;

public partial class UserRegistration
{
    public int UId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public int Age { get; set; }

    public string Gender { get; set; } = null!;

    public string Address { get; set; } = null!;

    public long PhoneNumber { get; set; }

    public int Id { get; set; }

    public virtual Login IdNavigation { get; set; } = null!;
}
