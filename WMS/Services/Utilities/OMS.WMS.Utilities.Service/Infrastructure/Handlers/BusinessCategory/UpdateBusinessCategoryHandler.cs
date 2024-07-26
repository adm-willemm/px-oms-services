using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateBusinessCategoryHandler : IRequestHandler<UpdateBusinessCategoryCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateBusinessCategoryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateBusinessCategoryCommand command, CancellationToken cancellationToken)
    {
        var BusinessCategory = await _utilityService.GetBusinessCategoryById(command.model.Id);
        if (BusinessCategory == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Business Category record to update!");

        command.model.Created = BusinessCategory.Created;
        command.model.CreatedBy = BusinessCategory.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateBusinessCategory(command.model.Adapt<BusinessCategory>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}