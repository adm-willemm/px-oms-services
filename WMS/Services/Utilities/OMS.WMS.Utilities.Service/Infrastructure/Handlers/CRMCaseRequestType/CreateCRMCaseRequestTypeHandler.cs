using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateCRMCaseRequestTypeHandler : IRequestHandler<CreateCRMCaseRequestTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateCRMCaseRequestTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateCRMCaseRequestTypeCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetCRMCaseRequestTypeByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "CRM Case Request Type already exists!");

        var existing = await _utilityService.GetCRMCaseRequestTypeByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "CRM Case Request Type already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateCRMCaseRequestType(command.model.Adapt<CRMCaseRequestType>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}