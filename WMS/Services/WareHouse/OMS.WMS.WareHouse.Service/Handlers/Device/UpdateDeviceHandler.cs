using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Warehouse.Data.Requests.Devices;
using OMS.WMS.WareHouse.Service.Commands;
using OMS.WMS.WareHouse.Service.Commands.Device;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers;

public class UpdateDeviceHandler : IRequestHandler<UpdateDeviceCommand, OMSResponse>
{
    private readonly IDeviceService _deviceService;
    public UpdateDeviceHandler(IDeviceService deviceService)
    {
        _deviceService = deviceService;  
    }

    public async Task<OMSResponse> Handle(UpdateDeviceCommand request, CancellationToken cancellationToken)
    {
        var result = await _deviceService.GetDeviceById(request.DeviceId);
        if (result.IsNull())
            return OMSResponse.CustomExistsResponse(result);

        result = UpdateDevice(result, request.UpdateDeviceRequest);

        if (!await _deviceService.UpdateDevice(result))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(result.Adapt<DeviceDto>());
    }

    private static BuildingBlocks.Domain.Entities.Device UpdateDevice(BuildingBlocks.Domain.Entities.Device company, UpdateDeviceRequest updateDeviceRequest)
    {
         company.DeviceTypeId = updateDeviceRequest.DeviceTypeId;
        company.SerialNo = updateDeviceRequest.SerialNo;
        company.Make = updateDeviceRequest.Make;
        company.Model = updateDeviceRequest.Model;
        company.IMEI_1 = updateDeviceRequest.IMEI_1;
        company.IMEI_2 = updateDeviceRequest.IMEI_2;
        company.PlatformVersion = updateDeviceRequest.PlatformVersion;
        return company;
    }
}
