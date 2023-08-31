using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Retailer.Service.Query.Contacts;

namespace OMS.WMS.Retailer.Service.Handler.Contact;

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
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<AddressTypeDto>>());
    }
}
