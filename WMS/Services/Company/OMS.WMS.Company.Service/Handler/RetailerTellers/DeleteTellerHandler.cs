using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.RetailerTellers;

public class DeleteTellerHandler : IRequestHandler<DeleteTellerCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public DeleteTellerHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(DeleteTellerCommand command, CancellationToken cancellationToken)
    {
        var instance = await _retailerService.GetRetailerTellerById(command.TellerId, command.RetailerId);
        if (instance == null)
            return OMSResponse.CustomExistsResponse(instance.Adapt<RetailerTellerDto>(), "Retailer Teller record not found!");

        instance.IsDeleted = true;
        var result = await _retailerService.UpdateRetailerTeller(instance);
        
        return OMSResponse.CustomResponse(result);
    }
}
