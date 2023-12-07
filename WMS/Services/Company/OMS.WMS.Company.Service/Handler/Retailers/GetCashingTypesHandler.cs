using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Company;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetCashingTypesHandler : IRequestHandler<GetCashingTypesQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;

    public GetCashingTypesHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }    

    public async Task<OMSResponse> Handle(GetCashingTypesQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _retailerService.GetCashingTypes(), "No Company Type record/s found!");
    }
}
