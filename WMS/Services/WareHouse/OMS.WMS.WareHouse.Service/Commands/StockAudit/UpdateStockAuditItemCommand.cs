using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.StockAudits;

public record UpdateStockAuditItemCommand(StockAuditItemDto StockAuditItemDto) : IRequest<OMSResponse>;