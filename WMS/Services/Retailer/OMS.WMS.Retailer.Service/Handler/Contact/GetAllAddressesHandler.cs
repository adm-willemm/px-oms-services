using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Retailer.Service.Query.Contacts;

namespace OMS.WMS.Retailer.Service.Handler.Contact;

public class GetAllAddressesHandler : IRequestHandler<GetAllAddressesQuery, OMSResponse>
{
    private readonly IContactService _contactService;
    public GetAllAddressesHandler(IContactService contactService)
    {
        _contactService = contactService; 
    }

    public async Task<OMSResponse> Handle(GetAllAddressesQuery request, CancellationToken cancellationToken)
    {
        var response = await _contactService.GetAddresses(request.Page, request.PageSize);

        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);
        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<AddressDto>>());
    }
}