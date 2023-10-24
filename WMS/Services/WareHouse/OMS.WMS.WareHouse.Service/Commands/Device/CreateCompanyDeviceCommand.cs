using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.Device;

public record CreateCompanyDeviceCommand(DeviceDto DeviceDto) : IRequest<OMSResponse>;