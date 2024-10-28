using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.StockTicket.Service.Interface;

public interface IStockTicketService: IBaseService<BuildingBlocks.Domain.Entities.StockTicket>
{
    Task<BuildingBlocks.Domain.Entities.StockTicket?> GetStockTicketByJobCardId(Guid id, CancellationToken token = default);
    Task<PageData<BuildingBlocks.Domain.Entities.StockTicket>> GetAllStockTickets(PaginationModel pagination, GetStockTicketsFilter filter, CancellationToken token = default);
    Task<List<StockTicketType>> GetAllStockTicketTypes(CancellationToken token = default);
    Task<IEnumerable<StockTicketStatus>> GetAllStockTicketStatusesAsync();
    Task<BuildingBlocks.Domain.Entities.StockTicket> CreateStockTicket(BuildingBlocks.Domain.Entities.StockTicket stockTicket);
    Task<bool> UpdateStockTicket(BuildingBlocks.Domain.Entities.StockTicket stockTicket);
    Task<BuildingBlocks.Domain.Entities.StockTicket> GetStockTicketById(Guid stockTicketId);
    Task<StockTicketItem> CreateStockTicketItem(StockTicketItem stockTicket);
    Task<IEnumerable<StockTicketItem>> GetAllStockTicketItems(Guid stockTicketId);
    Task<StockTicketItem> GetStockTicketItemById(Guid stockTicketItemId);
    Task<IEnumerable<StockTicketItemStatus>> GetStockTicketItemStatuses();
    Task<bool> UpdateStockTicketItem(StockTicketItem stockTicket);

    Task<PageData<StockTicketItem>> GetAllStockTicketItemsAsync(Guid stockTicketId, PaginationModel Pagination, BuildingBlocks.Domain.Filters.GetStockTicketItemsFilter filter, CancellationToken token = default);
    Task<bool> DeleteStockTicketItemAsync(Guid id, CancellationToken token = default);

    Task<int> GetTotalOfAssignedStockTicketsToFAFromOrToWarehouseByWarehouseIdAsync(Guid warehouseId);
}
