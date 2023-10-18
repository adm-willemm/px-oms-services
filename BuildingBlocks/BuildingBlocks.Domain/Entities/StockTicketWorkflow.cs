using System.Text.Json.Serialization;

namespace BuildingBlocks.Domain.Entities;

public partial class StockTicketWorkflow
{
    public Guid Id { get; set; }

    public Guid WorkflowId { get; set; }

    public int? WarehouseTypeID { get; set; }

    public string ProcessTypeCode { get; set; } = null!;

    public string TypicalRoleType { get; set; } = null!;

    public int NoteTypeId { get; set; }

    public int? FromStatusId { get; set; }

    public int? StockTicketWorkflowActionId { get; set; }

    public int? ToStatusId { get; set; }

    public bool RequireApproval { get; set; }

    public bool WriteTransaction { get; set; }

    public string ExtendedActionTypeHandler { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public virtual StockTicketStatus? FromStatus { get; set; }

    [JsonIgnore]
    public virtual StockTicketType NoteType { get; set; } = null!;

    [JsonIgnore]
    public virtual StockTicketWorkflowAction? StockTicketWorkflowAction { get; set; }

    [JsonIgnore]
    public virtual StockTicketStatus? ToStatus { get; set; }

    [JsonIgnore]
    public virtual WarehouseType? WarehouseType { get; set; }

    [JsonIgnore]
    public virtual Workflow Workflow { get; set; } = null!;
}
