using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands;

public record UpdateDeviceCommand(DeviceDto DeviceDto) : IRequest<OMSResponse>;
