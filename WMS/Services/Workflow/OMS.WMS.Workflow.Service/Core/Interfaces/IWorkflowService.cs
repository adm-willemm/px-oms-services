
namespace OMS.WMS.Workflow.Service.Core.Interfaces;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Domain.Filters;
using OMS.WMS.Workflow.Data.Models.Responses.StockTickes;

public interface IWorkflowService
{
    Task<WorkflowType> GetWorkflowTypeById(int id);

    Task<IEnumerable<WorkflowType>> GetWorkflowTypes();

    Task<IEnumerable<Workflow>> GetWorkflowsByWorkflowTypeId(int id);

    Task<Workflow> GetWorkflowById(Guid id);

    Task<IEnumerable<StockTicketWorkflow>> GetStockTicketWorkflowsByWorkflowId(Guid id);

    Task<IEnumerable<StockTicketWorkflow>> GetStockTicketWorkflowsByProcessTypeCodeAndFromStatusId(string processTypeCode, int fromStatusId);

    Task<IEnumerable<StockTicketWorkflow>> GetStockTicketWorkflows(BuildingBlocks.Domain.Filters.GetStockTicketWorkflowsFilter filter, CancellationToken token = default);

    Task<IEnumerable<StockTicketWorkflowAction>> GetStockTicketWorkflowActions();

    Task<IEnumerable<CRMCaseWorkflow>> GetCRMCaseWorkflowsByWorkflowId(Guid id);

    Task<IEnumerable<CRMCaseWorkflow>> GetCRMCaseWorkflowsByStepNameAndFromStatusId(string stepName, int fromStatusId);

    Task<IEnumerable<CRMCaseWorkflow>> GetCRMCaseWorkflows(BuildingBlocks.Domain.Filters.GetCRMCaseWorkflowsFilter filter, CancellationToken token = default);

    Task<StockTicketStatusChange> AddStockTicketStatusChangeAsync(StockTicketStatusChange statusChange);
    Task<CRMCaseStatusChange> AddCaseStatusChangeAsync(CRMCaseStatusChange statusChange);

    Task<ApprovalEvidenceStatusChange> AddApprovalEvidenceStatusChangeAsync(ApprovalEvidenceStatusChange statusChange);

    Task<JobCardStatusChange> AddJobCardStatusChangeAsync(JobCardStatusChange statusChange);

    Task<IEnumerable<ActionResponse>> GetStockTicketWorkflowActions(Guid stockTickeId);
}