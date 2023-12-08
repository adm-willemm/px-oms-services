
namespace OMS.WMS.Company.Service.Handler.Contact;

using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Query.Contacts;

public class GetAllRegionsHandler : IRequestHandler<GetAllRegionsQuery, OMSResponse>
{
    private readonly IRegionService _regionService;

    public GetAllRegionsHandler(IRegionService regionService)
    {
        _regionService = regionService;
    }
    public async Task<OMSResponse> Handle(GetAllRegionsQuery query, CancellationToken token = default)
    {
        var response = await _regionService.GetAllRegions(query.pagination, query.Filter, token);
        var data = response.EntityData?.Adapt<List<BuildingBlocks.Domain.Models.RegionDto>>();

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Regions = data,
                        CurrentPage = query.pagination.Page,
                        PageSize = query.pagination.PageSize,
                        OrderBy = query.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(response.TotalCount / (double)query.pagination.PageSize)
                    });
    }
}