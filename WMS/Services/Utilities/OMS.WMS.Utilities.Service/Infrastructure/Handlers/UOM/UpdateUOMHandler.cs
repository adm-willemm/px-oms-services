using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateUOMHandler : IRequestHandler<UpdateUOMCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateUOMHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateUOMCommand command, CancellationToken cancellationToken)
    {
        var UOM = await _utilityService.GetUOMById(command.model.Id);
        if (UOM == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find UOM record to update!");

        command.model.Created = UOM.Created;
        command.model.CreatedBy = UOM.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateUOM(command.model.Adapt<UOM>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}