using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateApprovalTypeHandler : IRequestHandler<CreateApprovalTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateApprovalTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateApprovalTypeCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetApprovalTypeByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Approval Type already exists!");

        var existing = await _utilityService.GetApprovalTypeByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Approval Type already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateApprovalType(command.model.Adapt<ApprovalType>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}