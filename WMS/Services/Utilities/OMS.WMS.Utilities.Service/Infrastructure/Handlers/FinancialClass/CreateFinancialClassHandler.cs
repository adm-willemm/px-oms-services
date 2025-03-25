using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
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
        var exist = await _utilityService.GetFinancialClassByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Financial Class already exists!");

        var existing = await _utilityService.GetFinancialClassByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Financial Class already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateFinancialClass(command.model.Adapt<FinancialClass>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}