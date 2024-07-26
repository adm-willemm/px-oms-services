using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateTellerTypeHandler : IRequestHandler<UpdateTellerTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateTellerTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateTellerTypeCommand command, CancellationToken cancellationToken)
    {
        var TellerType = await _utilityService.GetTellerTypeById(command.model.Id);
        if (TellerType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Teller Type record to update!");

        command.model.Created = TellerType.Created;
        command.model.CreatedBy = TellerType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateTellerType(command.model.Adapt<TellerType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}