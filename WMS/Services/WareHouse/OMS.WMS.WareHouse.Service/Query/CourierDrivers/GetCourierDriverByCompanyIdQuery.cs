using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Query.CourierDrivers;

public record GetCourierDriverByCompanyIdQuery(PaginationModel PaginationModel, Guid CompanyId) : IRequest<OMSResponse>;