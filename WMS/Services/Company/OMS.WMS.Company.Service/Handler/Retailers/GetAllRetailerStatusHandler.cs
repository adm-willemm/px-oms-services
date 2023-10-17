using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetAllRetailerStatusHandler : IRequestHandler<GetAllRetailerStatusQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetAllRetailerStatusHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetAllRetailerStatusQuery request, CancellationToken cancellationToken)
    {
        var response = await _retailerService.GetAllRetailerStatus();
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<List<RetailerStatusDto>>());
    }
}