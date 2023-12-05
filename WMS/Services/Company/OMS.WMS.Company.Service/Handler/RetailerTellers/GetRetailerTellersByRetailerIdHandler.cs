using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Data.Responses.Retailers;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.RetailerTellers;

public class GetRetailerTellersByRetailerIdHandler : IRequestHandler<GetRetailerTellersByRetailerIdQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetRetailerTellersByRetailerIdHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetRetailerTellersByRetailerIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _retailerService.GetRetailerTellersByCompanyId(query.RetailerId, query.Page, query.PageSize);
        return OMSResponse.CustomExistsResponse(response.Adapt<List<RetailerTellerDto>>());
    }
}