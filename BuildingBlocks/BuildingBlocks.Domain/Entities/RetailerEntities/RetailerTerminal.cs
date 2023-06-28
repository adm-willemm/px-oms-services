using BuildingBlocks.Domain.Entities.InventoryEntities;

namespace BuildingBlocks.Domain.Entities.RetailerEntities;

public partial class RetailerTerminal
{
    public Guid RetailerId { get; set; }

    public Guid InventoryId { get; set; }

    public int TerminalTypeId { get; set; }

    public Guid? RetailerTellerId { get; set; }

    public string TerminalNumber { get; set; } = null!;

    public string TemplateName { get; set; } = null!;

    public string FinancialClass { get; set; } = null!;

    public string CommisionClass { get; set; } = null!;

    public DateTimeOffset? ActivationDate { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Inventory Inventory { get; set; } = null!;

    public virtual RetailerProfile Retailer { get; set; } = null!;

    public virtual TerminalType TerminalType { get; set; } = null!;
}
