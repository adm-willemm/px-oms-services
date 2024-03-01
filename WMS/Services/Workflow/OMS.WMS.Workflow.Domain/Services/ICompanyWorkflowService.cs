
namespace OMS.WMS.Workflow.Domain.Services;

using BuildingBlocks.Domain.Models.Response;
using Entities = BuildingBlocks.Domain.Entities;

public interface ICompanyWorkflowService
{
    Task<List<Entities.CompanyWorkflowAction>> GetWorkflowActions();
    Task<List<Entities.CompanyWorkflowAction>> GetWorkflowActions(Guid cid);
    Task<ProcessWorkflowResponse> ProcessWorkflow(Models.Commands.ProcessCompanyWorkflowCommand cmd, CancellationToken token = default);
}
