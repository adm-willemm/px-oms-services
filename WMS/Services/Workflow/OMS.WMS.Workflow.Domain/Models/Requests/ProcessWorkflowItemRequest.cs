
namespace OMS.WMS.Workflow.Domain.Models.Requests;

public class ProcessWorkflowItemRequest
{
    public Guid Id { get; set; }
    public int ActionId { get; set; }
    public Guid UserId { get; set; }
}
