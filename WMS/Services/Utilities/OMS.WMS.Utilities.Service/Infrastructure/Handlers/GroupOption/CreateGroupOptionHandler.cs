using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateGroupOptionHandler : IRequestHandler<CreateGroupOptionCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateGroupOptionHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateGroupOptionCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetGroupOptionByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Group Option already exists!");

        var existing = await _utilityService.GetGroupOptionByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Group Option already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateGroupOption(command.model.Adapt<GroupOption>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}