namespace OMS.WMS.WareHouse.Service.Query.Warehouses;

public record GetWarehousesByCompanyIdQuery(int Page, int PageSize, Guid CompanyId) : IRequest<OMSResponse>;