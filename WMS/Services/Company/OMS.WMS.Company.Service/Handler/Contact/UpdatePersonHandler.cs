using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;

namespace OMS.WMS.Company.Service.Handler.Contact;

public class UpdatePersonHandler : IRequestHandler<UpdatePersonCommand, OMSResponse>
{
    private readonly IContactService _contactService;
    public UpdatePersonHandler(IContactService contactService)
    {
        _contactService = contactService;
    }

    public async Task<OMSResponse> Handle(UpdatePersonCommand command, CancellationToken cancellationToken)
    {
        var validationResult = new UpdatePersonRequestValidator().Validate(command.model);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        if (await _contactService.GetPersonByPersonId(command.model.Id) == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Person record to update!");

        if (await _contactService.UpdatePerson(command.model.Adapt<Person>()))
            return OMSResponse.SuccessResponse(command.model);
        
        return OMSResponse.CustomResponse(false);
    }
}
