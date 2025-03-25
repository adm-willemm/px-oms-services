using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateB2BChannelHandler : IRequestHandler<CreateB2BChannelCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateB2BChannelHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateB2BChannelCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetB2BChannelByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "B2B Channel already exists!");

        var existing = await _utilityService.GetB2BChannelByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "B2B Channel already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateB2BChannel(command.model.Adapt<B2BChannel>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}