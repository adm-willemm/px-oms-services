using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateProductClassHandler : IRequestHandler<CreateProductClassCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateProductClassHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateProductClassCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetProductClassByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Product Class already exists!");

        var existing = await _utilityService.GetProductClassByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Product Class already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateProductClass(command.model.Adapt<ProductClass>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}