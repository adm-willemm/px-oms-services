using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Data.Responses.Retailers;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetAllRetailerProfilesHandler : IRequestHandler<GetAllRetailerProfilesQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetAllRetailerProfilesHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetAllRetailerProfilesQuery query, CancellationToken cancellationToken)
    {
        var response = await _retailerService.GetAllRetailerProfiles(query.Page, query.PageSize, query.filter);
        return OMSResponse.CustomExistsResponse(new 
                    {
                        RetailerProfiles = response.EntityData.Adapt<List<RetailerProfileDto>>(),
                        CurrentPage = query.Page,
                        PageSize = query.PageSize,
                        TotalPages = (int)Math.Ceiling(response.TotalCount / (double)query.PageSize)
                    });
    }
}