using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateKeyAccountOptionHandler : IRequestHandler<UpdateKeyAccountOptionCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateKeyAccountOptionHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateKeyAccountOptionCommand command, CancellationToken cancellationToken)
    {
        var KeyAccountOption = await _utilityService.GetKeyAccountOptionById(command.model.Id);
        if (KeyAccountOption == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Key AccountOption record to update!");

        command.model.Created = KeyAccountOption.Created;
        command.model.CreatedBy = KeyAccountOption.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateKeyAccountOption(command.model.Adapt<KeyAccountOption>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}