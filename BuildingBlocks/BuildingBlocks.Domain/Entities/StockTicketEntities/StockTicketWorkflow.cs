using BuildingBlocks.Domain.Entities.WareHouseEntities;

namespace BuildingBlocks.Domain.Entities.StockTicketEntities;

public partial class StockTicketWorkflow
{
    public Guid WorkflowId { get; set; }

    public Guid? WarehouseId { get; set; }

    public int StockTicketTypeId { get; set; }

    public string StepName { get; set; } = null!;

    public int FromStatusId { get; set; }

    public string Action { get; set; } = null!;

    public int ToStatusId { get; set; }

    public bool RequireApproval { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual StockTicketStatus FromStatus { get; set; } = null!;

    public virtual StockTicketType StockTicketType { get; set; } = null!;

    public virtual StockTicketStatus ToStatus { get; set; } = null!;

    public virtual WareHouse? Warehouse { get; set; }

    public virtual Entities.StockTicketEntities.Workflow.Workflow Workflow { get; set; } = null!;
}
