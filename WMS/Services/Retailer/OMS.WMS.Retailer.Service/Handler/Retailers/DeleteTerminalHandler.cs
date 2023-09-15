using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Retailer.Service.Command.Retailer;

namespace OMS.WMS.Retailer.Service.Handler.Retailers;

public class DeleteTerminalHandler : IRequestHandler<DeleteTerminalCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public DeleteTerminalHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService; 
    }

    public async Task<OMSResponse> Handle(DeleteTerminalCommand request, CancellationToken cancellationToken)
    {
        var terminal = await _retailerService.GetTerminalByRetailerId(request.TellerId, request.RetailerId);
        if (terminal.IsNull())
            return OMSResponse.CustomExistsResponse(terminal);

        terminal.IsActive = false;
        terminal.IsDeleted = false;

        if (!await _retailerService.UpdateTerminal(terminal))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(terminal);
    }
}