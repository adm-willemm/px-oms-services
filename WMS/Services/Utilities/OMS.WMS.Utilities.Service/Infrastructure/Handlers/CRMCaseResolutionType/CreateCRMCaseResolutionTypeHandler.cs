using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateCRMCaseResolutionTypeHandler : IRequestHandler<CreateCRMCaseResolutionTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateCRMCaseResolutionTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateCRMCaseResolutionTypeCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetCRMCaseResolutionTypeByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "CRM Case Resolution Type already exists!");

        var existing = await _utilityService.GetCRMCaseResolutionTypeByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "CRM Case Resolution Type already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateCRMCaseResolutionType(command.model.Adapt<CRMCaseResolutionType>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}