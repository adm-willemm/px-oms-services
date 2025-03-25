using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateUOMCategoryHandler : IRequestHandler<CreateUOMCategoryCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateUOMCategoryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateUOMCategoryCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetUOMCategoryByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "UOM Category already exists!");

        var existing = await _utilityService.GetUOMCategoryByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "UOM Category already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateUOMCategory(command.model.Adapt<UOMCategory>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}