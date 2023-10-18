using Azure;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Data.Responses.Regions;
using OMS.WMS.Company.Data.Responses.Retailers;
using OMS.WMS.Company.Service.Query.General;

namespace OMS.WMS.Company.Service.Handler.Regions;

public class GetRegionsHandler : IRequestHandler<GetRegionsQuery, OMSResponse>
{
    private readonly IRegionService _regionService;
    public GetRegionsHandler(IRegionService regionService)
    {
        _regionService = regionService;
    }
    public async Task<OMSResponse> Handle(GetRegionsQuery request, CancellationToken cancellationToken)
    {
        var response = await _regionService.GetRegions(request.Page, request.PageSize);        
        return OMSResponse.CustomExistsResponse(new RegionListResponse
        {
             Regions = response.Item1.ReformedJson().Adapt<List<RegionDto>>(),
             CurrentPage = request.Page,
             PageSize = request.PageSize,
             TotalPages = (int)Math.Ceiling(response.Item2 / (double)request.PageSize)
        });
    }
}