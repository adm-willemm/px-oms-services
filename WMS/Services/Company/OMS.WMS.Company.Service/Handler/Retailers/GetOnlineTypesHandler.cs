using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Company;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetOnlineTypesHandler : IRequestHandler<GetOnlineTypesQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;

    public GetOnlineTypesHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }    

    public async Task<OMSResponse> Handle(GetOnlineTypesQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _retailerService.GetOnlineTypes(), "No Company Type record/s found!");
    }
}
