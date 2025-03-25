using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts;
using BuildingBlocks.Domain.Filters;

namespace OMS.WMS.Services.StockTicketService;

public interface IStockTicketService : IBaseService<StockTicket>
{
     Task<StockTicket?> GetStockTicketByJobCardId(Guid id, CancellationToken token = default);

    Task<PageData<StockTicket>> GetAllStockTickets(PaginationModel pagination, GetStockTicketsFilter filter, CancellationToken token = default);

    Task<List<StockTicketType>> GetAllStockTicketTypesAsync(CancellationToken token = default);

    Task<IEnumerable<StockTicketStatus>> GetAllStockTicketStatusesAsync();
}
