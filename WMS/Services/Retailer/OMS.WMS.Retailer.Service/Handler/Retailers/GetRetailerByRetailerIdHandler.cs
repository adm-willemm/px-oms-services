using OMS.WMS.Retailer.Data;
using OMS.WMS.Retailer.Service.Query.Retailer;

namespace OMS.WMS.Retailer.Service.Handler.Retailers;

public class GetRetailerByRetailerIdHandler : IRequestHandler<GetRetailerByRetailerIdQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetRetailerByRetailerIdHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetRetailerByRetailerIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _retailerService.GetRetailerByRetailerId(request.RetailerId);
      return OMSResponse.CustomExistsResponse(response.ToRetailerResponse());
    }
}