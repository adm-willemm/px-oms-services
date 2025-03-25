namespace OMS.WMS.Workflow.Domain.Models.Queries;

public class ProcessCompanyWorkflowQuery
{
    public Guid CompanyId { get; set; }
    public int ActionId { get; set; }
    public Guid UserId { get; set; }
}
