using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateRegionHandler : IRequestHandler<CreateRegionCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateRegionHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateRegionCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetRegionByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Region already exists!");

        var existing = await _utilityService.GetRegionByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Region already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateRegion(command.model.Adapt<Region>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}