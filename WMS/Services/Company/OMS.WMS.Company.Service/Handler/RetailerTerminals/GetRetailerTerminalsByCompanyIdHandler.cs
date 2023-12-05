using Azure;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using OMS.WMS.Company.Data.Responses.Retailers;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.RetailerTerminals;

public class GetRetailerTerminalsByCompanyIdHandler : IRequestHandler<GetRetailerTerminalsByCompanyIdQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetRetailerTerminalsByCompanyIdHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetRetailerTerminalsByCompanyIdQuery query, CancellationToken cancellationToken)
    {
        var result = await _retailerService.GetRetailerTerminalsByCompanyId(query.CompanyId, query.Page, query.PageSize);
        var data = result.EntityData?.Adapt<List<RetailerTerminalDto>>();

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Data = data,
                        CurrentPage = query.Page,
                        PageSize = query.PageSize,
                        TotalPages = (int)Math.Ceiling(result.TotalCount / (double)query.PageSize)
                    });
    }
}