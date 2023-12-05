using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.RetailerTerminals;

public class GetTerminalByIdHandler : IRequestHandler<GetTerminalByIdQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetTerminalByIdHandler(IRetailerService railerService)
    {
        _retailerService = railerService;
    }

    public async Task<OMSResponse> Handle(GetTerminalByIdQuery query, CancellationToken cancellationToken)
    {
        var result = await _retailerService.GetRetailerTerminalById(query.RetailerTerminalId);
        return OMSResponse.CustomExistsResponse(result.Adapt<List<RetailerTerminalDto>>());
    }
}