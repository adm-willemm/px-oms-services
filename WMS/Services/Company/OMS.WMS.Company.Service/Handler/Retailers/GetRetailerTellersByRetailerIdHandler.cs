using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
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

    public async Task<OMSResponse> Handle(GetRetailerTellersByRetailerIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _retailerService.GetRetailerTellersByCompanyId(query.RetailerId);
        return OMSResponse.CustomExistsResponse(response.Adapt<List<RetailerTellerDto>>());
    }
}