using OMS.WMS.Warehouse.Data.Models.Requests.Couriers;

namespace OMS.WMS.WareHouse.Service.Commands.Courier;

public record CreateCourierCommand(CreateCourierRequest CreateCourierRequest, Guid CompanyId) : IRequest<OMSResponse>;