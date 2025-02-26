using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.StockAudits;

public record CreateStockAuditCommand(StockAuditDto stockAuditDto) : IRequest<OMSResponse>;