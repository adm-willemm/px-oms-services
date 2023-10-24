using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Query.Warehouses;

public record ExportWarehouseCsvQuery(PaginationModel PaginationModel, GetWarehousesFilter getWarehousesFilter = null) : IRequest<ReportResponse>;