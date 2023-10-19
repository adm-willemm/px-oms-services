using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Contacts;

namespace OMS.WMS.Company.Service.Handler.Addresses;

public class GetAddressTypesHandler : IRequestHandler<GetAddressTypesQuery, OMSResponse>
{
    private readonly IContactService _contactService;
    public GetAddressTypesHandler(IContactService contactService)
    {
        _contactService = contactService;
    }
    public async Task<OMSResponse> Handle(GetAddressTypesQuery request, CancellationToken cancellationToken)
    {
        var response = await _contactService.GetAddressTypes();
        return OMSResponse.CustomExistsResponse(response.ReformedJson().Adapt<List<AddressTypeDto>>());
    }
}