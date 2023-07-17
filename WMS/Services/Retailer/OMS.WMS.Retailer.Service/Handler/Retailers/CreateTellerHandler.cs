using OMS.WMS.Retailer.Service.Command.Retailer;

namespace OMS.WMS.Retailer.Service.Handler.Retailers;

public class CreateTellerHandler : IRequestHandler<CreateTellerCommand, BaseApiResponse<bool>>
{
    private readonly IRetailerService _retailerService;
    public CreateTellerHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<BaseApiResponse<bool>> Handle(CreateTellerCommand request, CancellationToken cancellationToken)
    {
        var response = await _retailerService.CreateTeller(request.CreateTellerRequest, request.RetailerId);
        if (!response)
            return BaseApiResponse<bool>.ErrorResponse(RetailerServiceCustomMessages.TellerNotCreated);

        return BaseApiResponse<bool>.SuccessResponse(true);
    }
}