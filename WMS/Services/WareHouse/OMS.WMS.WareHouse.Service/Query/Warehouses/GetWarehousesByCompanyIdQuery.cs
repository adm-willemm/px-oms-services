using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Query.Warehouses;

public record GetWarehousesByCompanyIdQuery(PaginationModel PaginationModel, Guid CompanyId) : IRequest<OMSResponse>;