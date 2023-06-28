using System;
using System.Collections.Generic;
using BuildingBlocks.Domain.Entities.InventoryEntities;

namespace BuildingBlocks.Domain.Entities;

public partial class AccountingPeriod
{
    public Guid Id { get; set; }

    public int Year { get; set; }

    public string PeriodNo { get; set; } = null!;

    public DateTimeOffset ClosingDate { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsClosed { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<StockTake> StockTakes { get; } = new List<StockTake>();
}
