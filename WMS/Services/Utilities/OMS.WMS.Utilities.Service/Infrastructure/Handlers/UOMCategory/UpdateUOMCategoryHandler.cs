using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateUOMCategoryHandler : IRequestHandler<UpdateUOMCategoryCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateUOMCategoryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateUOMCategoryCommand command, CancellationToken cancellationToken)
    {
        var UOMCategory = await _utilityService.GetUOMCategoryById(command.model.Id);
        if (UOMCategory == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find UOM Category record to update!");

        command.model.Created = UOMCategory.Created;
        command.model.CreatedBy = UOMCategory.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateUOMCategory(command.model.Adapt<UOMCategory>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}