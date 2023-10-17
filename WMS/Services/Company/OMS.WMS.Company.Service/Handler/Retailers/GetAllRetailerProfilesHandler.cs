using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetAllRetailerProfilesHandler : IRequestHandler<GetAllRetailerProfilesQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetAllRetailerProfilesHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetAllRetailerProfilesQuery request, CancellationToken cancellationToken)
    {
        var response = await _retailerService.GetAllRetailerProfiles(request.Page, request.PageSize, request.GetRetailerFilter);
        return OMSResponse.CustomExistsResponse(response.Adapt<List<RetailerProfileDto>>());
    }
}