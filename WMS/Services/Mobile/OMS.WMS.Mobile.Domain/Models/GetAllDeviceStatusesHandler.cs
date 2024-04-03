
using MediatR;
using Mapster;

namespace OMS.WMS.Mobile.Domain.Models;

public class GetAllDeviceStatusesHandler : IRequestHandler<GetAllDeviceStatusesQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services.IRepositoryService<BuildingBlocks.Domain.Entities.DeviceStatus> _deviceStatusService;
    public GetAllDeviceStatusesHandler(BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services.IRepositoryService<BuildingBlocks.Domain.Entities.DeviceStatus> deviceStatusService)
    {
        _deviceStatusService = deviceStatusService;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(GetAllDeviceStatusesQuery query, CancellationToken cancellationToken)
    {
        var data = await _deviceStatusService.GetAsync(filter: e => e.IsActive);
        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomExistsResponse(data);
    }
}
