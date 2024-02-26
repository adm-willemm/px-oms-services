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

        var address = await _contactService.GetAddressById(command.model.Id);
        if (address == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Address record to update!");

        command.model.Created = address.Created;
        command.model.CreatedBy = address.CreatedBy;

        command.model.Modified = DateTimeOffset.Now;

        if (await _contactService.UpdateAddress(command.model.Adapt<Address>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}