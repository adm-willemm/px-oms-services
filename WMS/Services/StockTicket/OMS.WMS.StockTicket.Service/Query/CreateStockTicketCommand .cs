using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.StockTicket.Service.Query
{
    public record CreateStockTicketCommand(StockTicketDto stockTicket) : IRequest<OMSResponse>{}
}