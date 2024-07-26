using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateWHTClassHandler : IRequestHandler<UpdateWHTClassCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateWHTClassHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateWHTClassCommand command, CancellationToken cancellationToken)
    {
        var WHTClass = await _utilityService.GetWHTClassById(command.model.Id);
        if (WHTClass == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find WHT Class record to update!");

        command.model.Created = WHTClass.Created;
        command.model.CreatedBy = WHTClass.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateWHTClass(command.model.Adapt<WHTClass>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}