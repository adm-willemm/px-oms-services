using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateWHTTypeHandler : IRequestHandler<UpdateWHTTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateWHTTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateWHTTypeCommand command, CancellationToken cancellationToken)
    {
        var WHTType = await _utilityService.GetWHTTypeById(command.model.Id);
        if (WHTType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find WHT Type record to update!");

        command.model.Created = WHTType.Created;
        command.model.CreatedBy = WHTType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateWHTType(command.model.Adapt<WHTType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}