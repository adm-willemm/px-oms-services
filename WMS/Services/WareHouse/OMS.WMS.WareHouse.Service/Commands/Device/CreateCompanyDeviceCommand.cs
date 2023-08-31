using OMS.WMS.Warehouse.Data.Requests.Devices;

namespace OMS.WMS.WareHouse.Service.Commands.Device;

public record CreateCompanyDeviceCommand(CreateDeviceRequest CreateDeviceRequest, Guid CompanyId) : IRequest<OMSResponse>;