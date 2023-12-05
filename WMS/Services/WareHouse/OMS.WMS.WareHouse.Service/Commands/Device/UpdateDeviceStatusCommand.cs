using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands;

public record UpdateDeviceStatusCommand(DeviceDto DeviceDto) : IRequest<OMSResponse>;