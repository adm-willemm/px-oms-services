using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Company.Service.Command.Contacts;

namespace OMS.WMS.Company.Service.Handler.Contact;

public class DeletePersonHandler : IRequestHandler<DeletePersonCommand, OMSResponse>
{
    private readonly IContactService _contactService;
    public DeletePersonHandler(IContactService contactService)
    {
        _contactService = contactService; 
    }

    public async Task<OMSResponse> Handle(DeletePersonCommand command, CancellationToken cancellationToken)
    {
        var instance = await _contactService.GetPersonByCompanyId(command.PersonId, command.CompanyId);
        if (instance.IsNull())
            return OMSResponse.CustomExistsResponse(instance, CustomResponseMessages.NotFound("Person"));

        instance.IsDeleted = true;
        var result = await _contactService.UpdatePerson(instance);

        return OMSResponse.CustomResponse(result);
    }
}
