using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Retailer.Service.Query.RetailerUtilities;

namespace OMS.WMS.Retailer.Service.Handler.RetailerUtilities;

public class GetPaymentMethodsHandler : IRequestHandler<GetPaymentMethodsQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _retailerUtilityService;
    public GetPaymentMethodsHandler(IRetailerUtilityService retailerUtilityService)
    {
        _retailerUtilityService = retailerUtilityService;
    }

    public async Task<OMSResponse> Handle(GetPaymentMethodsQuery request, CancellationToken cancellationToken)
    {
        var response = await _retailerUtilityService.GetPaymentMethods();
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<PaymentMethodDto>>());
    }
}