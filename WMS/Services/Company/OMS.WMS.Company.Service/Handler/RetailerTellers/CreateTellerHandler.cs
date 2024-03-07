using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.RetailerTellers;

public class CreateTellerHandler : IRequestHandler<CreateTellerCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public CreateTellerHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(CreateTellerCommand command, CancellationToken cancellationToken)
    {
        var instance = await _retailerService.GetRetailerTellerByTellerNumber(command.model.TellerNumber);
        if (instance != null)
            return OMSResponse.CustomResponse(false, instance.Adapt<RetailerTellerDto>(), "Retailer Teller already exists!");

        var model = command.model.Adapt<RetailerTeller>();
        model.Id = Guid.NewGuid();
        model.TellerNumber = command.model.RetailerId;

        instance = await _retailerService.CreateRetailerTeller(model);
        if (instance != null)
            return OMSResponse.SuccessResponse(instance.Adapt<RetailerTellerDto>());

        return OMSResponse.CustomResponse(false);
    }
}