using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.BusinessHours;
using OMS.WMS.Company.Service.Command.Retailer;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateFinancialClassHandler : IRequestHandler<CreateFinancialClassCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateFinancialClassHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateFinancialClassCommand command, CancellationToken cancellationToken)
    {
        command.model.IsActive = true;

        var instance = await _utilityService.CreateFinancialClass(command.model.Adapt<FinancialClass>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}