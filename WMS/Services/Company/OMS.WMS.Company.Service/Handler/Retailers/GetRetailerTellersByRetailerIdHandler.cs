using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetRetailerTellersByRetailerIdHandler : IRequestHandler<GetRetailerTellersByRetailerIdQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetRetailerTellersByRetailerIdHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetRetailerTellersByRetailerIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _retailerService.GetRetailerTellersByCompanyId(request.RetailerId);
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<RetailerTellerDto>>());
    }
}