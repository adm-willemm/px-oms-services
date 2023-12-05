using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetRetailerByIdHandler : IRequestHandler<GetRetailerByIdQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetRetailerByIdHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetRetailerByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _retailerService.GetRetailerProfileById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<RetailerProfileDto>());
    }
}