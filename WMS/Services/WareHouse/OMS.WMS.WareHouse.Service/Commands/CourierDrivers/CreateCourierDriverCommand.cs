using OMS.WMS.Warehouse.Data.Models.Requests.CourierDrivers;

namespace OMS.WMS.WareHouse.Service.Commands.CourierDrivers;

public record CreateCourierDriverCommand(CreateCourierDriverRequest CreateCourierDriverRequest, Guid CompanyId) : IRequest<OMSResponse>;