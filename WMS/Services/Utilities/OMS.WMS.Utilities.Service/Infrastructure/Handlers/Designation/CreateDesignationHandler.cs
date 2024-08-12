using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateDesignationHandler : IRequestHandler<CreateDesignationCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateDesignationHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateDesignationCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetDesignationByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Designation already exists!");

        var existing = await _utilityService.GetDesignationByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Designation already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateDesignation(command.model.Adapt<Designation>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}