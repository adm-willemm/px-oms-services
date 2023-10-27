using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.WareHouse.Service.Commands.Device;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers;
using BuildingBlocks.Domain.Entities;
public class CreateCompanyDeviceHandler : IRequestHandler<CreateCompanyDeviceCommand, OMSResponse>
{
    private readonly IDeviceService _deviceService;
    public CreateCompanyDeviceHandler(IDeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    public async Task<OMSResponse> Handle(CreateCompanyDeviceCommand request, CancellationToken cancellationToken)
    {
        var result = await _deviceService.GetDeviceByImei(request.DeviceDto.IMEI_1, request.DeviceDto.IMEI_2);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(result.Adapt<DeviceDto>(), CustomResponseMessages.AlreadyExists("Company Device"));

        var response = await _deviceService.CreateCompanyDevice(request.DeviceDto.Adapt<Device>());
        if (response.IsNull())
            return OMSResponse.CustomResponse(false, CustomResponseMessages.NotCreated("Company Device"));
        return OMSResponse.CreatedResponse(response.Adapt<DeviceDto>());
    }
}