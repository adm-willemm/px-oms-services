using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateOnlineTypeHandler : IRequestHandler<UpdateOnlineTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateOnlineTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateOnlineTypeCommand command, CancellationToken cancellationToken)
    {
        var OnlineType = await _utilityService.GetOnlineTypeById(command.model.Id);
        if (OnlineType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Online Type record to update!");

        command.model.Created = OnlineType.Created;
        command.model.CreatedBy = OnlineType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateOnlineType(command.model.Adapt<OnlineType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}