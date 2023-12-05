using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Company;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetITCStatusesHandler : IRequestHandler<GetITCStatusesQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;

    public GetITCStatusesHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }    

    public async Task<OMSResponse> Handle(GetITCStatusesQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _retailerService.GetITCRiskTypes(), "No Company Type record/s found!");
    }
}
