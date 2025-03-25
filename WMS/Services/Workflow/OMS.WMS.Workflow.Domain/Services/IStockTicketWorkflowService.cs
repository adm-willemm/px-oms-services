namespace OMS.WMS.Workflow.Domain.Services;

using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Workflow.Domain.Models.Requests;
using Entities = BuildingBlocks.Domain.Entities;

public interface IStockTicketWorkflowService
{
    Task<List<Entities.StockTicketWorkflowAction>> GetWorkflowActions();
    Task<List<Entities.StockTicketWorkflowAction>> GetWorkflowActions(Guid cid);
    Task<StockTicketWorkflow> GetCurrentWorkflowStep(Guid stid, CancellationToken token = default);
    Task<Entities.StockTicket?> GetStockTicket(Guid id, CancellationToken token = default);
    Task<ProcessWorkflowResponse> ProcessWorkflow(Models.Commands.ProcessStockTicketWorkflowCommand cmd, CancellationToken token = default);

    Task<Entities.StockTicketWorkflow> AddStockTicketWorkflow(Entities.StockTicketWorkflow model);
    Task<bool> UpdateStockTicketWorkflow(Entities.StockTicketWorkflow model);

    Task<Entities.StockTicketWorkflow> GetStockTicketWorkflowById(Guid cid);

    Task<List<Entities.StockTicketWorkflow>> GetStockTicketWorkflows();

    Task<PageData<StockTicketWorkflow>> GetAllStockTicketWorkFlows(PaginationModel pagination, GetStockTicketWorkflowsFilter filter, CancellationToken token = default);
}