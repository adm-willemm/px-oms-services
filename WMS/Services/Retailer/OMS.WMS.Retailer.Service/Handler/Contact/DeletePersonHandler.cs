using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Retailer.Service.Command.Contacts;

namespace OMS.WMS.Retailer.Service.Handler.Contact;

public class DeletePersonHandler : IRequestHandler<DeletePersonCommand, OMSResponse>
{
    private readonly IContactService _contactService;
    public DeletePersonHandler(IContactService contactService)
    {
        _contactService = contactService; 
    }

    public async Task<OMSResponse> Handle(DeletePersonCommand request, CancellationToken cancellationToken)
    {
        var person = await _contactService.GetPersonByCompanyId(request.PersonId, request.CompanyId);
        if (person.IsNull())
            return OMSResponse.CustomExistsResponse(person);

        person.IsActive = false;
        person.IsDeleted = true;

        if (!await _contactService.UpdatePerson(person))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(person);
    }
}
