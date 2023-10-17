using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetRetailerByIdHandler : IRequestHandler<GetRetailerByIdQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetRetailerByIdHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetRetailerByIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _retailerService.GetRetailerById(request.Id);
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<RetailerProfileDto>());
    }
}