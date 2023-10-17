using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Contacts;

namespace OMS.WMS.Company.Service.Handler.Contact;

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
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<List<AddressDto>>());
    }
}