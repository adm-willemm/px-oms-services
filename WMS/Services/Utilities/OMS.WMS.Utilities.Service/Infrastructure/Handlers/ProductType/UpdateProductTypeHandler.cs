using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateProductTypeHandler : IRequestHandler<UpdateProductTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateProductTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateProductTypeCommand command, CancellationToken cancellationToken)
    {
        var ProductType = await _utilityService.GetProductTypeById(command.model.Id);
        if (ProductType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Product Type record to update!");

        command.model.Created = ProductType.Created;
        command.model.CreatedBy = ProductType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateProductType(command.model.Adapt<ProductType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}