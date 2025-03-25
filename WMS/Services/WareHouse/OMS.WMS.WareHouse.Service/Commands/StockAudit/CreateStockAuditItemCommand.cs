using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.StockAudits;

public record CreateStockAuditItemCommand(StockAuditItemDto stockAuditItemDto) : IRequest<OMSResponse>;