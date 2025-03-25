namespace OMS.WMS.Workflow.Domain.Services;

using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Workflow.Domain.Models.Requests;
using Entities = BuildingBlocks.Domain.Entities;

public interface ICRMCaseWorkflowService
{
    Task<List<Entities.CRMCaseWorkflowAction>> GetWorkflowActions();
    Task<List<Entities.CRMCaseWorkflowAction>> GetWorkflowActions(Guid cid);
    Task<CRMCaseWorkflow> GetCurrentWorkflowStep(Guid stid, CancellationToken token = default);
    Task<Entities.CRMCase?> GetCRMCase(Guid id, CancellationToken token = default);
    Task<ProcessWorkflowResponse> ProcessWorkflow(Models.Commands.ProcessCRMCaseWorkflowCommand cmd, CancellationToken token = default);

    Task<Entities.CRMCaseWorkflow> AddCRMCaseWorkflow(Entities.CRMCaseWorkflow model);
    Task<bool> UpdateCRMCaseWorkflow(Entities.CRMCaseWorkflow model);

    Task<Entities.CRMCaseWorkflow> GetCRMCaseWorkflowById(Guid cid);

    Task<List<Entities.CRMCaseWorkflow>> GetCRMCaseWorkflows();

    Task<PageData<CRMCaseWorkflow>> GetAllCRMCaseWorkFlows(PaginationModel pagination, GetCRMCaseWorkflowsFilter filter, CancellationToken token = default);
}