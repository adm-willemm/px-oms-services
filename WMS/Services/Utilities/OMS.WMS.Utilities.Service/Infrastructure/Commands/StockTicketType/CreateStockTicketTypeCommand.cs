
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateStockTicketTypeCommand(BuildingBlocks.Domain.Models.StockTicketTypeDto model) : IRequest<OMSResponse> { }