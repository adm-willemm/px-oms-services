using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.BusinessHours;
using OMS.WMS.Company.Service.Command.Retailer;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateKeyAccountOptionHandler : IRequestHandler<CreateKeyAccountOptionCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateKeyAccountOptionHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateKeyAccountOptionCommand command, CancellationToken cancellationToken)
    {
        command.model.IsActive = true;

        var instance = await _utilityService.CreateKeyAccountOption(command.model.Adapt<KeyAccountOption>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}