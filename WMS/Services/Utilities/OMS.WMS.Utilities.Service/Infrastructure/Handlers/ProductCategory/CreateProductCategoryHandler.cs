using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateProductCategoryHandler : IRequestHandler<CreateProductCategoryCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateProductCategoryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateProductCategoryCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetProductCategoryByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Product Category already exists!");

        var existing = await _utilityService.GetProductCategoryByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Product Category already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateProductCategory(command.model.Adapt<ProductCategory>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}