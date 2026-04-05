using System;
using System.Collections.Generic;

namespace Bailiffs.Domain;

public partial class DebtorProperty
{
    public int Id { get; set; }

    public int DebtorId { get; set; }

    public string PropertyType { get; set; } = null!;

    public string? Description { get; set; }

    public decimal? EstimatedValue { get; set; }

    public bool? IsArrested { get; set; }

    public virtual Debtor Debtor { get; set; } = null!;
}
