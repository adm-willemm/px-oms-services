using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Responses.Devices;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.Device;

namespace OMS.WMS.WareHouse.Service.Handlers;

public class GetDeviceByCompanyIdHandler : IRequestHandler<GetDeviceByCompanyIdQuery, OMSResponse>
{
    private readonly IDeviceService _deviceService;
    public GetDeviceByCompanyIdHandler(IDeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    public async Task<OMSResponse> Handle(GetDeviceByCompanyIdQuery request, CancellationToken cancellationToken)
    {
        throw new NotSupportedException();
    }
}