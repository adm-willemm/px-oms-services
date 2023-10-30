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
    public async Task<OMSResponse> Handle(GetRegionsQuery query, CancellationToken cancellationToken)
    {
        var instance = await _regionService.GetRegions(new PaginationModel { Page = query.Page, PageSize = query.PageSize });
        return OMSResponse.CustomExistsResponse(instance.EntityData.Adapt<List<RegionDto>>());
    }
}