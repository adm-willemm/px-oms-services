using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateDistrictHandler : IRequestHandler<UpdateDistrictCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateDistrictHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateDistrictCommand command, CancellationToken cancellationToken)
    {
        var District = await _utilityService.GetMagisterialDistrictById(command.model.Id);
        if (District == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Magisterial District record to update!");

        command.model.Created = District.Created;
        command.model.CreatedBy = District.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateMagisterialDistrict(command.model.Adapt<District>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}