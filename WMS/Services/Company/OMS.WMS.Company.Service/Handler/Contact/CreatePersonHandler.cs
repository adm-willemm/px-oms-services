using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Company.Service.Command.Contacts;

namespace OMS.WMS.Company.Service.Handler.Contact;

public class CreatePersonHandler : IRequestHandler<CreatePersonCommand, OMSResponse>
{
    private readonly IContactService _contactService;
    public CreatePersonHandler(IContactService contactService)
    {
        _contactService = contactService;
    }

    public async Task<OMSResponse> Handle(CreatePersonCommand request, CancellationToken cancellationToken)
    {
        var result = await _contactService.GetPersonByIdNumber(request.CreatePersonRequest.IDNumber);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(result);

        request.CreatePersonRequest.CompanyId = request.CompanyId;
        var response = await _contactService.CreatePerson(request.CreatePersonRequest, request.CompanyId);

        if (response.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(response);
    }
}