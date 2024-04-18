using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class WHTClass
{
    public int Id { get; set; }

    public int WHTTypeId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public double WHTSalesAmount { get; set; }

    public double WHTValidationAmount { get; set; }

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<Company> Companies { get; } = new List<Company>();

    public virtual WHTType WHTType { get; set; } = null!;
}
