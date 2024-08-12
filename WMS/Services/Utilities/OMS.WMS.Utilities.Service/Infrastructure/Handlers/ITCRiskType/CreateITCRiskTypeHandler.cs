using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateITCRiskTypeHandler : IRequestHandler<CreateITCRiskTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateITCRiskTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateITCRiskTypeCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetITCRiskTypeByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "ITC Risk Type already exists!");

        var existing = await _utilityService.GetITCRiskTypeByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "ITC Risk Type already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateITCRiskType(command.model.Adapt<ITCRiskType>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}