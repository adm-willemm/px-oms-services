using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Query.Contacts;

namespace OMS.WMS.Retailer.Service.Handler.Contact;

public class GetAddressByIdHandler : IRequestHandler<GetAddressByIdQuery, OMSResponse>
{
    private readonly IContactService _contactService;
    public GetAddressByIdHandler(IContactService contactService)
    {
        _contactService = contactService;
    }

    public async Task<OMSResponse> Handle(GetAddressByIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _contactService.GetAddressById(request.AddressId);
        if (response.IsNull())
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<AddressDto>());
    }
}