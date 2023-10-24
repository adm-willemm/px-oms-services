using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.WareHouse.Service.Commands;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers;
using BuildingBlocks.Domain.Entities;

public class UpdateDeviceHandler : IRequestHandler<UpdateDeviceCommand, OMSResponse>
{
    private readonly IDeviceService _deviceService;
    public UpdateDeviceHandler(IDeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    public async Task<OMSResponse> Handle(UpdateDeviceCommand request, CancellationToken cancellationToken)
    {
        var result = await _deviceService.GetDeviceById(request.DeviceDto.Id);
        if (result.IsNull())
            return OMSResponse.CustomExistsResponse(result);

        if (!await _deviceService.UpdateDevice(request.DeviceDto.Adapt<Device>()))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(request.DeviceDto);
    }
}