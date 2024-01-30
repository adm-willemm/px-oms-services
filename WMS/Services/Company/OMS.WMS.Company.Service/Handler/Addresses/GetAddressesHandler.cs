using Azure.Core;
using Azure;
using Mapster;
using OMS.WMS.Company.Service.Query.BankDetail;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Addresses;

public class GetAddressesHandler : IRequestHandler<GetAddressesQuery, OMSResponse>
{
    private readonly IContactService _contactService;

    public GetAddressesHandler(IContactService contactService)
    {
        _contactService = contactService;
    }

    public async Task<OMSResponse> Handle(GetAddressesQuery query, CancellationToken cancellationToken)
    {
        var result = await _contactService.GetAddresses(query.pagination, query.Filter);
        var data = result.EntityData;
        return OMSResponse.CustomExistsResponse(
                   new
                   {
                       Data = data,
                       CurrentPage = query.pagination.Page,
                       PageSize = query.pagination.PageSize,
                       OrderBy = query.pagination.SortBy,
                       TotalPages = (int)Math.Ceiling(result.TotalCount / (double)query.pagination.PageSize)
                   });
    }
}