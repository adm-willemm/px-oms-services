using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Query.Warehouses;

public record GetAllWarehousesQuery(PaginationModel PaginationModel, GetWarehousesFilter GetWarehousesFilter = null) : IRequest<OMSResponse>;