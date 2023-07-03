using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Retailer.Service.Query;

namespace OMS.WMS.Retailer.Service.Handler;

public class GetRetailerByRetailerIdHandler : IRequestHandler<GetRetailerByRetailerIdQuery, BaseApiResponse<RetailerProfileResponse>>
{
    private readonly IRetailerService _retailerService;
    public GetRetailerByRetailerIdHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;   
    }

    public async Task<BaseApiResponse<RetailerProfileResponse>> Handle(GetRetailerByRetailerIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _retailerService.GetRetailerByRetailerId(request.RetailerId);
        if (result is null) return BaseApiResponse<RetailerProfileResponse>.ErrorResponse(RetailerServiceCustomMessages.RetailerNotFound);

        return new BaseApiResponse<RetailerProfileResponse>();
    }
}