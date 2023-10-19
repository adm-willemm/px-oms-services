using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetRetailerTerminalsByCompanyIdHandler : IRequestHandler<GetRetailerTerminalsByCompanyIdQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetRetailerTerminalsByCompanyIdHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetRetailerTerminalsByCompanyIdQuery query, CancellationToken cancellationToken)
    {
        var result = await _retailerService.GetRetailerTerminalsByCompanyId(query.CompanyId);
        return OMSResponse.CustomExistsResponse(result.Adapt<List<RetailerTerminalDto>>());
    }
}