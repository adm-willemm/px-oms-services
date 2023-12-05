using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts;

namespace OMS.WMS.Services.StockTicketService;

public interface IStockTicketService : IBaseService<StockTicket>
{
     Task<StockTicket?> GetStockTicketByJobCardId(Guid id, CancellationToken token = default);
}
