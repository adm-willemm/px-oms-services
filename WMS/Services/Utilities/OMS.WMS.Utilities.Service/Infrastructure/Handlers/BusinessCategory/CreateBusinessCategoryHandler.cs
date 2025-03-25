using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateBusinessCategoryHandler : IRequestHandler<CreateBusinessCategoryCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateBusinessCategoryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateBusinessCategoryCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetBusinessCategoryByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Business Category already exists!");

        var existing = await _utilityService.GetBusinessCategoryByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Business Category already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateBusinessCategory(command.model.Adapt<BusinessCategory>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}