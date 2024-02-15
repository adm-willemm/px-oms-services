namespace OMS.WMS.Workflow.Domain.Services;

using OMS.WMS.Workflow.Domain.Models.Requests;
using Entities = BuildingBlocks.Domain.Entities;

public interface IStockTicketWorkflowService
{
    Task<List<Entities.StockTicketWorkflowAction>> GetWorkflowActions();
    Task<List<Entities.StockTicketWorkflowAction>> GetWorkflowActions(Guid cid);
    Task<Entities.StockTicket?> GetStockTicket(Guid id, CancellationToken token = default);
    Task<Entities.StockTicketWorkflow?> GetCurrentWorkflowActionForStockTicket(Guid id, int actid, CancellationToken token = default);
    Task<(bool success, bool approvalRequired)> TryProcessWorkflow(Models.Commands.ProcessStockTicketWorkflowCommand cmd, CancellationToken token = default);
}