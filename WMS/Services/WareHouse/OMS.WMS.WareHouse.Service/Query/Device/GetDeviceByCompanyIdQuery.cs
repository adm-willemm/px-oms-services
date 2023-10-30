using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Query.Device;

public record GetDeviceByCompanyIdQuery(PaginationModel PaginationModel, Guid CompanyId) : IRequest<OMSResponse>;