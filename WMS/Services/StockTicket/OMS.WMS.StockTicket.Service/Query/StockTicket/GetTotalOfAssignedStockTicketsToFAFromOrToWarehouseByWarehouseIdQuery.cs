using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.StockTicket.Service.Query.StockTicket
{
    public record GetTotalOfAssignedStockTicketsToFAFromOrToWarehouseByWarehouseIdQuery(Guid warehouseId) : IRequest<OMSResponse> { }
}