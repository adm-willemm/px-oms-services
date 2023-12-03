using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.Contacts;

namespace OMS.WMS.Company.Service.Handler.Contact;

public class CreatePersonHandler : IRequestHandler<CreatePersonCommand, OMSResponse>
{
    private readonly IContactService _contactService;
    private readonly ICompanyService _companyService;
    public CreatePersonHandler(IContactService contactService, ICompanyService companyService)
    {
        _contactService = contactService;
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(CreatePersonCommand command, CancellationToken cancellationToken)
    {
        var instance = await _contactService.GetPersonByCompanyAndIdNumber(command.model.CompanyId, command.model.IDNumber);
        if (instance != null)
            return OMSResponse.RecordExistsConflictResponse(command.model.Adapt<PersonDto>(), "Person record already exists!");

        command.model.Id = Guid.NewGuid();
        instance = await _contactService.CreatePerson(command.model.Adapt<Person>());
        if (instance != null)
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}