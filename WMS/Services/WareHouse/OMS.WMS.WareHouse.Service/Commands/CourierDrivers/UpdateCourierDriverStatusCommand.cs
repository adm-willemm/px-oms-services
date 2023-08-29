using OMS.WMS.Warehouse.Data.Requests.CourierDrivers;

namespace OMS.WMS.WareHouse.Service.Commands.CourierDrivers;

public record UpdateCourierDriverStatusCommand(UpdateCourierDriverStatusRequest UpdateCourierDriverStatusRequest, Guid CompanyId) : IRequest<OMSResponse>;