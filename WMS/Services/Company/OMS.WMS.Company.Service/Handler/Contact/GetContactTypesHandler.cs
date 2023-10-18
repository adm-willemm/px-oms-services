using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Contacts;

namespace OMS.WMS.Company.Service.Handler.Contact;

public class GetContactTypesHandler : IRequestHandler<GetContactTypesQuery, OMSResponse>
{
    private readonly IContactService _contactService;
    public GetContactTypesHandler(IContactService contactService)
    {
        _contactService = contactService;
    }

    public async Task<OMSResponse> Handle(GetContactTypesQuery request, CancellationToken cancellationToken)
    {
        var response = await _contactService.GetContactTypes();
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<List<ContactTypeDto>>());
    }
}