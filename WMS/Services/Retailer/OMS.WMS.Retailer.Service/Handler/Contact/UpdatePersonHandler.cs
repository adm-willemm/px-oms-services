using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using FluentValidation.Results;
using Mapster;
using OMS.WMS.Retailer.Data.Requests.Contact;
using OMS.WMS.Retailer.Data.Validators.Contacts;
using OMS.WMS.Retailer.Service.Command.Contacts;

namespace OMS.WMS.Retailer.Service.Handler.Contact;

public class UpdatePersonHandler : IRequestHandler<UpdatePersonCommand, OMSResponse>
{
    private readonly IContactService _contactService;
    public UpdatePersonHandler(IContactService contactService)
    {
        _contactService = contactService;
    }

    public async Task<OMSResponse> Handle(UpdatePersonCommand request, CancellationToken cancellationToken)
    {
        var personRequest = request.UpdatePersonRequest;

        var validationResult = ValidateRequest(personRequest);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var person = await _contactService.GetPersonByPersonId(request.PersonId);
        if (person.IsNull())
            return OMSResponse.CustomExistsResponse(person);

        person = ToPerson(person, personRequest);
        if (!await _contactService.UpdatePerson(person))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(person.Adapt<PersonDto>());
    }

    private static ValidationResult ValidateRequest(UpdatePersonRequest updatePersonRequest)
    => new UpdatePersonRequestValidator().Validate(updatePersonRequest);

    private static Person ToPerson(Person person, UpdatePersonRequest updatePersonRequest)
    {
        person.TitleId = updatePersonRequest.TitleId;
        person.GenderId = updatePersonRequest.GenderId;
        person.DesignationId = updatePersonRequest.DesignationId;
        person.FirstName = updatePersonRequest.FirstName;
        person.Surname = updatePersonRequest.Surname;
        person.OtherName = updatePersonRequest.OtherName;
        person.DOB = updatePersonRequest.DOB;
        person.IDNumber = updatePersonRequest.IDNumber;
        person.PassportNumber = updatePersonRequest.PassportNumber;
        person.EmployeeNumber = updatePersonRequest.EmployeeNumber;
        person.Department = updatePersonRequest.Department;
        return person;
    }
}
