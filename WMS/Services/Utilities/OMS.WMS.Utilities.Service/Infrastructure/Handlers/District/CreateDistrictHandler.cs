using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateDistrictHandler : IRequestHandler<CreateDistrictCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateDistrictHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateDistrictCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetMagisterialDistrictByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Magisterial District already exists!");

        var existing = await _utilityService.GettMagisterialDistrictByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Magisterial District already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateMagisterialDistrict(command.model.Adapt<District>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}