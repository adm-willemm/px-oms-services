using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Contacts;

namespace OMS.WMS.Company.Service.Handler.Contact;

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
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<AddressDto>());
    }
}