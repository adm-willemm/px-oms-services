
namespace OMS.WMS.Workflow.Domain.Services;

using Entities = BuildingBlocks.Domain.Entities;

public interface ICompanyWorkflowService
{
    Task<List<Entities.CompanyWorkflowAction>> GetWorkflowActions();
    Task<List<Entities.CompanyWorkflowAction>> GetWorkflowActions(Guid cid);
    Task<bool> ProcessWorkflow(Models.Commands.ProcessCompanyWorkflowCommand cmd, CancellationToken token = default);
}
