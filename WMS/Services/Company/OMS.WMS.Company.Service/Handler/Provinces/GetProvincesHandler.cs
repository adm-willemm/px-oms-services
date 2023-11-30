using Azure;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Data.Responses.Provinces;
using OMS.WMS.Company.Data.Responses.Retailers;
using OMS.WMS.Company.Service.Query.General;

namespace OMS.WMS.Company.Service.Handler.Provinces;

public class GetProvincesHandler : IRequestHandler<GetProvincesQuery, OMSResponse>
{
    private readonly IProvinceService _provinceService;
    public GetProvincesHandler(IProvinceService ProvincesService)
    {
        _provinceService = ProvincesService;
    }
    public async Task<OMSResponse> Handle(GetProvincesQuery query, CancellationToken cancellationToken)
    {
        var instance = await _provinceService.GetProvinces(new PaginationModel { Page = query.Page, PageSize = query.PageSize });
        return OMSResponse.CustomExistsResponse(instance.EntityData.Adapt<List<ProvinceDto>>());
    }
}