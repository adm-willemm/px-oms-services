using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateCommissionClassHandler : IRequestHandler<CreateCommissionClassCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateCommissionClassHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateCommissionClassCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetCommissionClassByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Commission Class already exists!");

        var existing = await _utilityService.GetCommissionClassByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Commission Class already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateCommissionClass(command.model.Adapt<CommissionClass>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}