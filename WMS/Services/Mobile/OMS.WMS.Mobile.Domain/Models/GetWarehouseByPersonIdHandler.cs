
using MediatR;
using Mapster;

namespace OMS.WMS.Mobile.Domain.Models;

public class GetWarehouseByPersonIdHandler : IRequestHandler<GetWarehouseByPersonIdQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services.IRepositoryService<BuildingBlocks.Domain.Entities.Device> _deviceService;
    private readonly BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services.IRepositoryService<BuildingBlocks.Domain.Entities.Warehouse> _warehouseService;
    public GetWarehouseByPersonIdHandler(BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services.IRepositoryService<BuildingBlocks.Domain.Entities.Device> deviceService,
        BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services.IRepositoryService<BuildingBlocks.Domain.Entities.Warehouse> warehouseService)
    {
        _deviceService = deviceService;
        _warehouseService = warehouseService;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(GetWarehouseByPersonIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _warehouseService.GetSingleAsync(e => e.PersonId == query.personId);
        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomExistsResponse(data.Adapt<BuildingBlocks.Domain.Models.WarehouseDto>());
    }
}
