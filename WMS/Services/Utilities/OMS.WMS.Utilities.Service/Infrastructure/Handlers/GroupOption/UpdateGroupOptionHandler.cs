using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateGroupOptionHandler : IRequestHandler<UpdateGroupOptionCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateGroupOptionHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateGroupOptionCommand command, CancellationToken cancellationToken)
    {
        var GroupOption = await _utilityService.GetGroupOptionById(command.model.Id);
        if (GroupOption == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Group Option record to update!");

        command.model.Created = GroupOption.Created;
        command.model.CreatedBy = GroupOption.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateGroupOption(command.model.Adapt<GroupOption>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}