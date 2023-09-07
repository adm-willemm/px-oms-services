using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Query.Contacts;

namespace OMS.WMS.Retailer.Service.Handler.Contact;

public class GetSinglePersonByIdHandler : IRequestHandler<GetSinglePersonByIdQuery, OMSResponse>
{
    private readonly IContactService _contactService;
    public GetSinglePersonByIdHandler(IContactService contactService)
    {
        _contactService = contactService;
    }

    public async Task<OMSResponse> Handle(GetSinglePersonByIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _contactService.GetPersonByPersonId(request.PersonId);
        if (response.IsNull())
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<PersonDto>());
    }
}