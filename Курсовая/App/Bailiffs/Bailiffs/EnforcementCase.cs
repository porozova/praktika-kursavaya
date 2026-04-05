using System;
using System.Collections.Generic;

namespace Bailiffs.Domain;

public partial class EnforcementCase
{
    public int Id { get; set; }

    public int DebtorId { get; set; }

    public int BailiffId { get; set; }

    public string CaseNumber { get; set; } = null!;

    public DateOnly CaseDate { get; set; }

    public decimal DebtAmount { get; set; }

    public string? Status { get; set; }

    public virtual Bailiff Bailiff { get; set; } = null!;

    public virtual Debtor Debtor { get; set; } = null!;

    public virtual ICollection<EnforcementAction> EnforcementActions { get; set; } = new List<EnforcementAction>();
}
