
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateStockTicketTypeCommand(BuildingBlocks.Domain.Models.StockTicketTypeDto model) : IRequest<OMSResponse>;