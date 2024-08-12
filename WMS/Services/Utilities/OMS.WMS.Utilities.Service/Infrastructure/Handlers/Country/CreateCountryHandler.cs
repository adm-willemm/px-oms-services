using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateCountryHandler : IRequestHandler<CreateCountryCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateCountryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateCountryCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetCountryByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Country already exists!");

        var existing = await _utilityService.GetCountryByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Country already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateCountry(command.model.Adapt<Country>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}