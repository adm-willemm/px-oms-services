using System.Text.Json.Serialization;

namespace BuildingBlocks.Domain.Entities;

public partial class WarehouseType
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public bool IsOperational { get; set; }

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public virtual ICollection<StockTicketWorkflow> StockTicketWorkflows { get; set; } = new List<StockTicketWorkflow>();

    [JsonIgnore]
    public virtual ICollection<Warehouse> Warehouses { get; set; } = new List<Warehouse>();
}
