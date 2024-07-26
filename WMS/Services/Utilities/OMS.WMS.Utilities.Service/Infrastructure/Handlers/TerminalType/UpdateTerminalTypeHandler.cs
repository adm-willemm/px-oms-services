using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateTerminalTypeHandler : IRequestHandler<UpdateTerminalTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateTerminalTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateTerminalTypeCommand command, CancellationToken cancellationToken)
    {
        var TerminalType = await _utilityService.GetTerminalTypeById(command.model.Id);
        if (TerminalType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Terminal Type record to update!");

        command.model.Created = TerminalType.Created;
        command.model.CreatedBy = TerminalType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateTerminalType(command.model.Adapt<TerminalType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}