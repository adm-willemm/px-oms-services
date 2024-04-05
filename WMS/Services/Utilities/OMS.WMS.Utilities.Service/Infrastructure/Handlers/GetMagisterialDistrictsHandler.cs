using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;
using OMS.WMS.Company.Service.Query.Retailer;
using OMS.WMS.Utilities.Service.Query;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetMagisterialDistrictsHandler : IRequestHandler<GetMagisterialDistrictsQuery, OMSResponse>
{
    private readonly IUtilitiesService _utilitiesService;
    public GetMagisterialDistrictsHandler(IUtilitiesService utilitiesService)
    {
        _utilitiesService = utilitiesService;
    }

    public async Task<OMSResponse> Handle(GetMagisterialDistrictsQuery query, CancellationToken cancellationToken)
    {
        var result = await _utilitiesService.GetMagisterialDistricts(query.pagination, query.Filter, cancellationToken);
        var data = result.EntityData;

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Data = data,
                        CurrentPage = query.pagination.Page,
                        PageSize = query.pagination.PageSize,
                        OrderBy = query.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(result.TotalCount / (double)query.pagination.PageSize)
                    });
    }
}
