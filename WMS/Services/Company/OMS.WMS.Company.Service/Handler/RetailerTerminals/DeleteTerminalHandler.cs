using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.RetailerTerminals;

public class DeleteTerminalHandler : IRequestHandler<DeleteTerminalCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public DeleteTerminalHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(DeleteTerminalCommand command, CancellationToken cancellationToken)
    {
        var instance = await _retailerService.GetRetailerTerminalByRetailerId(command.TellerId, command.RetailerId);
        if (instance == null)
            return OMSResponse.CustomExistsResponse(instance.Adapt<RetailerTerminalDto>(), "Retailer Terminal record not found!");

        instance.IsDeleted = false;
        var result = await _retailerService.UpdateRetailerTerminal(instance);

        return OMSResponse.CustomResponse(result);
    }
}