using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.RetailerTerminals;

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
            return OMSResponse.CustomExistsResponse(terminal, CustomResponseMessages.NotFound("Terminal"));

        terminal.IsActive = false;
        terminal.IsDeleted = false;

        var result = await _retailerService.UpdateTerminal(terminal);
        return OMSResponse.CustomResponse(result);
    }
}