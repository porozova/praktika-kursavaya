using System;
using System.Collections.Generic;

namespace Bailiffs.Domain;

public partial class EnforcementAction
{
    public int Id { get; set; }

    public int CaseId { get; set; }

    public DateOnly ActionDate { get; set; }

    public string ActionType { get; set; } = null!;

    public string? Description { get; set; }

    public string? Result { get; set; }

    public virtual EnforcementCase Case { get; set; } = null!;
}
