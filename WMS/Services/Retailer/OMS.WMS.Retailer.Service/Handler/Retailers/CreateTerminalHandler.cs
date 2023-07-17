using OMS.WMS.Retailer.Service.Command.Retailer;

namespace OMS.WMS.Retailer.Service.Handler.Retailers;

public class CreateTerminalHandler : IRequestHandler<CreateTerminalCommand, BaseApiResponse<bool>>
{
    private readonly IRetailerService _retailerService;
    public CreateTerminalHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<BaseApiResponse<bool>> Handle(CreateTerminalCommand request, CancellationToken cancellationToken)
    {
        var response = await _retailerService.CreateTerminal(request.CreateTerminalRequest, request.RetailerId);
        if (!response)
            return BaseApiResponse<bool>.ErrorResponse(RetailerServiceCustomMessages.TerminalNotCreated);

        return BaseApiResponse<bool>.SuccessResponse(true);
    }
}