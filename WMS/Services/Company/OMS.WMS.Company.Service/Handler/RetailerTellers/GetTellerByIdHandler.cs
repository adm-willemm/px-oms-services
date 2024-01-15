using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.RetailerTerminals;

public class GetTellerByIdHandler : IRequestHandler<GetTellerByIdQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetTellerByIdHandler(IRetailerService railerService)
    {
        _retailerService = railerService;
    }

    public async Task<OMSResponse> Handle(GetTellerByIdQuery query, CancellationToken cancellationToken)
    {
        var result = await _retailerService.GetRetailerTellerById(query.TellerId);
        return OMSResponse.CustomExistsResponse(result.Adapt<RetailerTellerDto>());
    }
}