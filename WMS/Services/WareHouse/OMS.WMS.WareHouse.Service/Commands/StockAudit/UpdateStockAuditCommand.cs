using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.StockAudits;

public record UpdateStockAuditCommand(StockAuditDto StockAuditDto) : IRequest<OMSResponse>;