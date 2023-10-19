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

    public async Task<OMSResponse> Handle(GetSinglePersonByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _contactService.GetPersonByPersonId(query.PersonId);
        return OMSResponse.CustomExistsResponse(response.Adapt<PersonDto>());
    }
}