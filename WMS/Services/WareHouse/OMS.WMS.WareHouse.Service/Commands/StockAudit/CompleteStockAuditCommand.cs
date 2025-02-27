using BuildingBlocks.Domain.Models;
using OMS.WMS.Warehouse.Domain.Models.Requests;

namespace OMS.WMS.WareHouse.Service.Commands.StockAudits;

public record CompleteStockAuditCommand(CompleteStockAuditRequest request) : IRequest<OMSResponse>;