namespace OMS.WMS.Workflow.Domain.Services;

using Entities = BuildingBlocks.Domain.Entities;

public interface IStockTicketWorkflowService
{
    Task<List<Entities.StockTicketWorkflowAction>> GetWorkflowActions();
    Task<List<Entities.StockTicketWorkflowAction>> GetWorkflowActions(Guid cid);
    Task<(bool success, bool approvalRequired)> TryProcessWorkflow(Models.Commands.ProcessStockTicketWorkflowCommand cmd, CancellationToken token = default);
}