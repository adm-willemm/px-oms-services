using OMS.WMS.Warehouse.Data.Models.Requests.Devices;

namespace OMS.WMS.WareHouse.Service.Commands;

public record UpdateDeviceCommand(UpdateDeviceRequest UpdateDeviceRequest, Guid DeviceId, Guid CompanyId) : IRequest<OMSResponse>;
