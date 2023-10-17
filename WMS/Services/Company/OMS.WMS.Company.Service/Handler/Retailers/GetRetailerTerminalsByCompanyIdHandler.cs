using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetRetailerTerminalsByCompanyIdHandler : IRequestHandler<GetRetailerTerminalsByCompanyIdQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetRetailerTerminalsByCompanyIdHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetRetailerTerminalsByCompanyIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _retailerService.GetRetailerTerminalsByCompanyId(request.CompanyId);
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(result).Adapt<List<RetailerTerminalDto>>());
    }
}