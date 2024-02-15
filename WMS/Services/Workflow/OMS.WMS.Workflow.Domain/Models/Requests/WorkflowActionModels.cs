using System.Text.Json;

namespace OMS.WMS.Workflow.Domain.Models.Requests;

public class WorkflowActionModel
{
    public Guid StockTicketId { get; set; } = Guid.Empty;
    public Guid CurrentUserId { get; set; } = Guid.Empty;
    public bool IsValid() => !StockTicketId.Equals(Guid.Empty) && !CurrentUserId.Equals(Guid.Empty);
}
public class DispatchActionModel : WorkflowActionModel
{
    public Guid ToWarehouseId { get; set; } = Guid.Empty;
    public new bool IsValid() => base.IsValid() && !ToWarehouseId.Equals(Guid.Empty);
}
public class ProcessWorkflowItemRequest
{
    public Guid Id { get; set; }
    public int ActionId { get; set; }
    public Guid UserId { get; set; }
    public JsonElement? ActionModel { get; set; }
}
