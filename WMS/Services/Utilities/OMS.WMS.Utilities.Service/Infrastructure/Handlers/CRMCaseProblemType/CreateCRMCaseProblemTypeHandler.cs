using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateCRMCaseProblemTypeHandler : IRequestHandler<CreateCRMCaseProblemTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateCRMCaseProblemTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateCRMCaseProblemTypeCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetCRMCaseProblemTypeByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "CRM Case Problem Type already exists!");

        var existing = await _utilityService.GetCRMCaseProblemTypeByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "CRM Case Problem Type already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateCRMCaseProblemType(command.model.Adapt<CRMCaseProblemType>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}