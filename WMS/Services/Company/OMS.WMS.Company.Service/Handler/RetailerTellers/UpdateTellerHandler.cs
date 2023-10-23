using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.RetailerTellers;

public class UpdateTellerHandler : IRequestHandler<UpdateTellerCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public UpdateTellerHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(UpdateTellerCommand command, CancellationToken cancellationToken)
    {
        if (await _retailerService.GetRetailerTellerById(command.model.Id, command.model.CompanyId) == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Retailer Teller record to update!");

        if (await _retailerService.UpdateRetailerTeller(command.model.Adapt<RetailerTeller>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}