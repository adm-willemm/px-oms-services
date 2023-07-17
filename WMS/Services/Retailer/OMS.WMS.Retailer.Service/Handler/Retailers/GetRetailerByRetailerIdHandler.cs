using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Query.Retailer;

namespace OMS.WMS.Retailer.Service.Handler.Retailers;

public class GetRetailerByRetailerIdHandler : IRequestHandler<GetRetailerByRetailerIdQuery, BaseApiResponse<RetailerProfileDto>>
{
    private readonly IRetailerService _retailerService;
    public GetRetailerByRetailerIdHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<BaseApiResponse<RetailerProfileDto>> Handle(GetRetailerByRetailerIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _retailerService.GetRetailerByRetailerId(request.RetailerId);
        if (response.IsNull()) return BaseApiResponse<RetailerProfileDto>.ErrorResponse(RetailerServiceCustomMessages.RetailerNotFound);

        return BaseApiResponse<RetailerProfileDto>.SuccessResponse(response.Adapt<RetailerProfileDto>());
    }
}