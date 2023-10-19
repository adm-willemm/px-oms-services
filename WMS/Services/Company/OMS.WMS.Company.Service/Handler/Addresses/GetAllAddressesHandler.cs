using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Data.Responses.Addresses;
using OMS.WMS.Company.Data.Responses.Retailers;
using OMS.WMS.Company.Service.Query.Contacts;

namespace OMS.WMS.Company.Service.Handler.Addresses;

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
        return OMSResponse.CustomExistsResponse(new AddressListResponse
        {
            Addresses = response.Item1.ReformedJson().Adapt<List<AddressDto>>(),
            CurrentPage = request.Page,
            PageSize = request.PageSize,
            TotalPages = (int)Math.Ceiling(response.Item2 / (double)request.PageSize)
        });
    }
}