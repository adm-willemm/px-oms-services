using OMS.WMS.Warehouse.Data.Requests.Courier;

namespace OMS.WMS.WareHouse.Service.Commands.Courier;

public record CreateCourierCommand(CreateCourierRequest CreateCourierRequest, Guid CompanyId) : IRequest<OMSResponse>;