using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateAddressTypeHandler : IRequestHandler<UpdateAddressTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateAddressTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateAddressTypeCommand command, CancellationToken cancellationToken)
    {
        var addressType = await _utilityService.GetAddressTypeById(command.model.Id);
        if (addressType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Address Type record to update!");

        command.model.Created = addressType.Created;
        command.model.CreatedBy = addressType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateAddressType(command.model.Adapt<AddressType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}