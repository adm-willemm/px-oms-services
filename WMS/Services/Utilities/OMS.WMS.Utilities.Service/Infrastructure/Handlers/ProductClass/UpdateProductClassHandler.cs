using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateProductClassHandler : IRequestHandler<UpdateProductClassCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateProductClassHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateProductClassCommand command, CancellationToken cancellationToken)
    {
        var ProductClass = await _utilityService.GetProductClassById(command.model.Id);
        if (ProductClass == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Product Class record to update!");

        command.model.Created = ProductClass.Created;
        command.model.CreatedBy = ProductClass.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateProductClass(command.model.Adapt<ProductClass>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}