using OMS.WMS.Warehouse.Data.Models.Requests.Couriers;

namespace OMS.WMS.WareHouse.Service.Commands.Couriers;

public record UpdateCourierCommand(UpdateCourierRequest UpdateCourierRequest, Guid CompanyId) : IRequest<OMSResponse>;