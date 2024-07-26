using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateDesignationHandler : IRequestHandler<UpdateDesignationCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateDesignationHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateDesignationCommand command, CancellationToken cancellationToken)
    {
        var Designation = await _utilityService.GetDesignationById(command.model.Id);
        if (Designation == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Designation record to update!");

        command.model.Created = Designation.Created;
        command.model.CreatedBy = Designation.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateDesignation(command.model.Adapt<Designation>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}