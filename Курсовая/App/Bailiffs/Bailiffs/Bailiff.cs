using System;
using System.Collections.Generic;

namespace Bailiffs.Domain;

public partial class Bailiff
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Rank { get; set; }

    public string? Department { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<EnforcementCase> EnforcementCases { get; set; } = new List<EnforcementCase>();
}
