using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Contacts;

namespace OMS.WMS.Company.Service.Handler.Contact;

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
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<PersonDto>());
    }
}