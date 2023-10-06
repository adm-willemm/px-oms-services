using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Requests.Devices;
using OMS.WMS.WareHouse.Service.Commands.Device;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers;

public class CreateCompanyDeviceHandler : IRequestHandler<CreateCompanyDeviceCommand, OMSResponse>
{
    private readonly IDeviceService _deviceService;
    public CreateCompanyDeviceHandler(IDeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    public async Task<OMSResponse> Handle(CreateCompanyDeviceCommand request, CancellationToken cancellationToken)
    {
        var deviceRequest = request.CreateDeviceRequest;
        var result = await _deviceService.GetDeviceByImei(deviceRequest.IMEI_1, deviceRequest.IMEI_2);
        if (result.IsNotNull())
            return OMSResponse.CustomObjectExistsResponse(result.Adapt<DeviceDto>());

        var response = await _deviceService.CreateCompanyDevice(deviceRequest.ToDeviceDb(request.CompanyId));
        if (response.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(response.Adapt<DeviceDto>());
    }
}