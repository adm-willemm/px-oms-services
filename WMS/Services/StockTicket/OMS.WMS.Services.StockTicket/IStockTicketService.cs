using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts;

namespace OMS.WMS.Services.StockTicketService;

public interface IStockTicketService : IBaseService<StockTicket>
{
}
