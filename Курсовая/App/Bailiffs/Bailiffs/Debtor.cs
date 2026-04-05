using System;
using System.Collections.Generic;

namespace Bailiffs.Domain;

public partial class Debtor
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string? Passport { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<DebtorProperty> DebtorProperties { get; set; } = new List<DebtorProperty>();

    public virtual ICollection<EnforcementCase> EnforcementCases { get; set; } = new List<EnforcementCase>();
}
