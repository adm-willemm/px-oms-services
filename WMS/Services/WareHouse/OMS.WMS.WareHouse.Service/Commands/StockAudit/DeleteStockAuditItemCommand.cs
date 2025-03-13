using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.StockAudits;

public record DeleteStockAuditItemCommand(Guid Id) : IRequest<OMSResponse>;