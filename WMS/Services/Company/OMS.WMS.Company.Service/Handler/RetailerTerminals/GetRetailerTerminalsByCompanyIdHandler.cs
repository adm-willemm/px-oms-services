using Azure;
using BuildingBlocks.Domain.Models;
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

    public async Task<OMSResponse> Handle(GetRetailerTerminalsByCompanyIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _retailerService.GetRetailerTerminalsByCompanyId(request.CompanyId, request.Page, request.PageSize);
        return OMSResponse.CustomExistsResponse(new RetailerTerminalListResponse
        {
            Terminals = result.Item1.Adapt<List<RetailerTerminalDto>>(),
            CurrentPage = request.Page,
            PageSize = request.PageSize,
            TotalPages = (int)Math.Ceiling(result.Item2 / (double)request.PageSize)
        });
    }
}