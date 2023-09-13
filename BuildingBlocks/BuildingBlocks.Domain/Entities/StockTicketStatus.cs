namespace BuildingBlocks.Domain.Entities;

public partial class StockTicketStatus
{
    public int Id { get; set; }

    public int StockTicketTypeId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<StockTicketStatusChange> StockTicketStatusChanges { get; set; } = new List<StockTicketStatusChange>();

    public virtual StockTicketType StockTicketType { get; set; } = null!;

    public virtual ICollection<StockTicketWorkflow> StockTicketWorkflowFromStatuses { get; set; } = new List<StockTicketWorkflow>();

    public virtual ICollection<StockTicketWorkflow> StockTicketWorkflowToStatuses { get; set; } = new List<StockTicketWorkflow>();

    public virtual ICollection<StockTicket> StockTickets { get; set; } = new List<StockTicket>();
}
