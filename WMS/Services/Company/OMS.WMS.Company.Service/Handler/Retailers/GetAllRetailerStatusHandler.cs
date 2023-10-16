using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetAllRetailerStatusHandler : IRequestHandler<GetAllRetailerStatusQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetAllRetailerStatusHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetAllRetailerStatusQuery request, CancellationToken cancellationToken)
    {
        var retailerStatusList = await _retailerService.GetAllRetailerStatus();
        return OMSResponse.CustomExistsResponse(retailerStatusList);
    }
}
