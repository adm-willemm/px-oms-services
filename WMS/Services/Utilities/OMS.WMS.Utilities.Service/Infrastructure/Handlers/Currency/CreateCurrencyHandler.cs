using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateCurrencyHandler : IRequestHandler<CreateCurrencyCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateCurrencyHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateCurrencyCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetCurrencyByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Currency already exists!");

        var existing = await _utilityService.GetCurrencyByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Currency already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateCurrency(command.model.Adapt<Currency>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}