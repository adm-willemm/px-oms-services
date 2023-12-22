using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.StockTicket.Service.Interface;

public interface IWorkFlowService
{    
    Task<PageData<Workflow>> GetAllWorkFlows(PaginationModel pagination, GetStockTicketWorkflowsFilter filter, CancellationToken token = default);
    Task<List<StockTicketType>> GetAllStockTicketTypes(CancellationToken token = default);
    Task<IEnumerable<StockTicketStatus>> GetAllStockTicketStatusesAsync();
    Task<BuildingBlocks.Domain.Entities.StockTicket> CreateStockTicket(BuildingBlocks.Domain.Entities.StockTicket stockTicket);
    Task<bool> UpdateStockTicket(Workflow workFlow);
    Task<Workflow?> GetWorkFlowById(Guid id);
    Task<Workflow> CreateWorkFlow(Workflow workFlow);
    Task<IEnumerable<StockTicketItem>> GetAllStockTicketItems(Guid stockTicketId);
    Task<StockTicketItem> GetStockTicketItemById(Guid stockTicketItemId);
    Task<IEnumerable<StockTicketItemStatus>> GetStockTicketItemStatuses();
    Task<bool> UpdateWorkFlow(Workflow workFlow);
}
