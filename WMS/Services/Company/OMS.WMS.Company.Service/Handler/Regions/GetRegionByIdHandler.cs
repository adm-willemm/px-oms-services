using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Implementation;
using OMS.WMS.Company.Service.Query.Contacts;
using OMS.WMS.Company.Service.Query.General;

namespace OMS.WMS.Company.Service.Handler.Regions;

public class GetRegionByIdHandler : IRequestHandler<GetRegionByIdQuery, OMSResponse>
{
    private readonly IRegionService _regionService;
    public GetRegionByIdHandler(IRegionService regionService)
    {
        _regionService = regionService;
    }

    public async Task<OMSResponse> Handle(GetRegionByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _regionService.GetRegionById(query.regionId);
        return OMSResponse.CustomExistsResponse(response);
    }
}