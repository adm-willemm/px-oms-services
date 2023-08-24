using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Command.Retailer;

namespace OMS.WMS.Retailer.Service.Handler.Retailers;

public class CreateTerminalHandler : IRequestHandler<CreateTerminalCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public CreateTerminalHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(CreateTerminalCommand request, CancellationToken cancellationToken)
    {
        var result = await _retailerService.GetTerminalByTerminalNumber(request.CreateTerminalRequest.TerminalNumber);

        if (result.IsNotNull())
            return OMSResponse.CustomObjectExistsResponse(result.Adapt<RetailerTerminalDto>());

        var response = await _retailerService.CreateTerminal(request.CreateTerminalRequest, request.RetailerId);
        if (response.IsNull())
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(response);
    }
}