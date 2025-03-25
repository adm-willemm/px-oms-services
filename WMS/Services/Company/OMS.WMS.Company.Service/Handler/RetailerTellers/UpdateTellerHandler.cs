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
        var retailerTeller = await _retailerService.GetRetailerTellerById(command.model.Id, command.model.CompanyId);
        if (retailerTeller == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Retailer Teller record to update!");

        command.model.Created = retailerTeller.Created;
        command.model.CreatedBy = retailerTeller.CreatedBy;
        command.model.Modified = DateTimeOffset.Now;

        if (await _retailerService.UpdateRetailerTeller(command.model.Adapt<RetailerTeller>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}