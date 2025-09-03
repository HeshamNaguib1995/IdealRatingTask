using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class PersonDetail
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? TelephoneNumber { get; set; }

    public string? Address { get; set; }

    public string? Country { get; set; }
}
