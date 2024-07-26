using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateProductCategoryHandler : IRequestHandler<UpdateProductCategoryCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateProductCategoryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateProductCategoryCommand command, CancellationToken cancellationToken)
    {
        var ProductCategory = await _utilityService.GetProductCategoryById(command.model.Id);
        if (ProductCategory == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Product Category record to update!");

        command.model.Created = ProductCategory.Created;
        command.model.CreatedBy = ProductCategory.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateProductCategory(command.model.Adapt<ProductCategory>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}