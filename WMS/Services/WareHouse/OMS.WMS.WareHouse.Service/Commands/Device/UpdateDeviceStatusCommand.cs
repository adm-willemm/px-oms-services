using OMS.WMS.Warehouse.Data.Models.Requests.Devices;

namespace OMS.WMS.WareHouse.Service.Commands;

public record UpdateDeviceStatusCommand(UpdateDeviceStatusRequest UpdateDeviceStatusRequest, Guid CompanyId) : IRequest<OMSResponse>;