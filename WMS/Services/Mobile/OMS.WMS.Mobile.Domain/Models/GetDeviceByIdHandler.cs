
using MediatR;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace OMS.WMS.Mobile.Domain.Models;

public class GetDeviceByIdHandler : IRequestHandler<GetDeviceByIdQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services.IRepositoryService<BuildingBlocks.Domain.Entities.Device> _deviceService;

    public GetDeviceByIdHandler(BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services.IRepositoryService<BuildingBlocks.Domain.Entities.Device> deviceService)
    {
        _deviceService = deviceService;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(GetDeviceByIdQuery query, CancellationToken cancellationToken)
    {
        
        var data = await _deviceService.GetByKeyAsync(x => x.Id == query.DeviceId, includeFunc: c=> c.Include(x => x.Person));   
        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomExistsResponse(data.Adapt<GetDeviceResponse>());
    }
}
