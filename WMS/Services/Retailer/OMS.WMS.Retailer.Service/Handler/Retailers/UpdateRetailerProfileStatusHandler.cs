using OMS.WMS.Retailer.Service.Command.Retailer;

namespace OMS.WMS.Retailer.Service.Handler.Retailers;

public class UpdateRetailerProfileStatusHandler : IRequestHandler<UpdateRetailerProfileStatusCommand, BaseApiResponse<bool>>
{
    private readonly IRetailerService _retailerService;
    public UpdateRetailerProfileStatusHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService; 
    }

    public async Task<BaseApiResponse<bool>> Handle(UpdateRetailerProfileStatusCommand request, CancellationToken cancellationToken)
    {
        var result = await _retailerService.UpdateRetailerProfileStatus(request.UpdateRetailerStatusRequest.RetailerStatusId, request.RetailerId);
        if(!result)
            return BaseApiResponse<bool>.ErrorResponse(RetailerServiceCustomMessages.RetailerStatusNotUpdated);

        return BaseApiResponse<bool>.SuccessResponse(result);
    }
}