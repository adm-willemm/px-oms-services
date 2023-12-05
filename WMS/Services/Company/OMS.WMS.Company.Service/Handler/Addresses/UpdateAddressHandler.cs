using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;

namespace OMS.WMS.Company.Service.Handler.Addresses;

public class UpdateAddressHandler : IRequestHandler<UpdateAddressCommand, OMSResponse>
{
    private readonly IContactService _contactService;
    public UpdateAddressHandler(IContactService contactService)
    {
        _contactService = contactService;
    }

    public async Task<OMSResponse> Handle(UpdateAddressCommand command, CancellationToken cancellationToken)
    {
        var validationResult = new UpdateAddressRequestValidator().Validate(command.model);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        if (await _contactService.GetAddressById(command.model.Id) == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Address record to update!");

        if (await _contactService.UpdateAddress(command.model.Adapt<Address>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}