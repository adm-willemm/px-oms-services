using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateRegionHandler : IRequestHandler<UpdateRegionCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateRegionHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateRegionCommand command, CancellationToken cancellationToken)
    {
        var Region = await _utilityService.GetRegionById(command.model.Id);
        if (Region == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Region record to update!");

        command.model.Created = Region.Created;
        command.model.CreatedBy = Region.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateRegion(command.model.Adapt<Region>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}