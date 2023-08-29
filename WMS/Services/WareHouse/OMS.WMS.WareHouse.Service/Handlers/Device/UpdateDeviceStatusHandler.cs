using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.WareHouse.Service.Commands;
using OMS.WMS.WareHouse.Service.Commands.Device;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers;

public class UpdateDeviceStatusHandler : IRequestHandler<UpdateDeviceStatusCommand, OMSResponse>
{
    private readonly IDeviceService _deviceService;
    public UpdateDeviceStatusHandler(IDeviceService deviceService)
    {
       _deviceService = deviceService;
    }

    public async Task<OMSResponse> Handle(UpdateDeviceStatusCommand request, CancellationToken cancellationToken)
    {
        var result = await _deviceService.GetDeviceById(request.UpdateDeviceStatusRequest.DeviceId);
        if (result.IsNull())
            return OMSResponse.CustomExistsResponse(result);

        result.IsActive = request.UpdateDeviceStatusRequest.IsActive;
        if (!await _deviceService.UpdateDevice(result))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(true);
    }
}
