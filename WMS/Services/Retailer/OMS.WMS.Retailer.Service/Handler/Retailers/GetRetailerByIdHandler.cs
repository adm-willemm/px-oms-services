using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Query.Retailer;

namespace OMS.WMS.Retailer.Service.Handler.Retailers;

public class GetRetailerByIdHandler : IRequestHandler<GetRetailerByIdQuery, BaseApiResponse<RetailerProfileDto>>
{
    private readonly IRetailerService _retailerService;
    public GetRetailerByIdHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<BaseApiResponse<RetailerProfileDto>> Handle(GetRetailerByIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _retailerService.GetRetailerById(request.Id);
        if (response.IsNull()) return BaseApiResponse<RetailerProfileDto>.ErrorResponse(RetailerServiceCustomMessages.RetailerNotFound);

        return BaseApiResponse<RetailerProfileDto>.SuccessResponse(response.Adapt<RetailerProfileDto>());
    }
}