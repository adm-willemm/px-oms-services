using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetRetailerByRetailerIdHandler : IRequestHandler<GetRetailerByRetailerIdQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetRetailerByRetailerIdHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetRetailerByRetailerIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _retailerService.GetRetailerProfileByRetailerId(query.RetailerId);
        return OMSResponse.CustomExistsResponse(response.Adapt<RetailerProfileDto>());
    }
}