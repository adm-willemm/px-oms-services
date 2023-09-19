using OMS.WMS.Retailer.Data;
using OMS.WMS.Retailer.Service.Query.Retailer;

namespace OMS.WMS.Retailer.Service.Handler.Retailers;

public class GetRetailerByIdHandler : IRequestHandler<GetRetailerByIdQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetRetailerByIdHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetRetailerByIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _retailerService.GetRetailerById(request.Id);
        return OMSResponse.CustomExistsResponse(response.ToRetailerResponse());
    }
}