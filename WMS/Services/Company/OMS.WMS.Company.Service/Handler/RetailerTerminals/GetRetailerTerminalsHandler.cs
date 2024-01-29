using Azure;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using OMS.WMS.Company.Data.Responses.Retailers;
using OMS.WMS.Company.Service.Query.Company;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.RetailerTerminals;

public class GetRetailerTerminalsHandler : IRequestHandler<GetAllRetailerTerminalsQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetRetailerTerminalsHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetAllRetailerTerminalsQuery query, CancellationToken cancellationToken)
    {
        var result = await _retailerService.GetAllRetailerTerminals(query.pagination, query.Filter, cancellationToken);
        var data = result.EntityData?.Adapt<List<RetailerTerminalDto>>();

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