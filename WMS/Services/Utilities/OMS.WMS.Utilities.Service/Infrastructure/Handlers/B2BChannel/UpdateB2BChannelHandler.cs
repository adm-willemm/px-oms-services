using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateB2BChannelHandler : IRequestHandler<UpdateB2BChannelCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateB2BChannelHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateB2BChannelCommand command, CancellationToken cancellationToken)
    {
        var B2BChannel = await _utilityService.GetB2BChannelById(command.model.Id);
        if (B2BChannel == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find B2B Channel record to update!");

        command.model.Created = B2BChannel.Created;
        command.model.CreatedBy = B2BChannel.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateB2BChannel(command.model.Adapt<B2BChannel>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}