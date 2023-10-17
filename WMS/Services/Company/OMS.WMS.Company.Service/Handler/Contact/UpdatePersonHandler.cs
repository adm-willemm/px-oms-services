using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using FluentValidation.Results;
using Mapster;
using OMS.WMS.Company.Data.Requests.Contact;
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

    public async Task<OMSResponse> Handle(UpdatePersonCommand request, CancellationToken cancellationToken)
    {
        var personRequest = request.UpdatePersonRequest;

        var validationResult = ValidateRequest(personRequest);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var person = await _contactService.GetPersonByPersonId(personRequest.PersonId);
        if (person.IsNull())
            return OMSResponse.CustomExistsResponse(person, CustomResponseMessages.NotFound("Person"));

        person = ToPerson(person, personRequest);
        if (!await _contactService.UpdatePerson(person))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(JsonConverterExtension.ReformedJson(person).Adapt<PersonDto>());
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
