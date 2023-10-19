using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Data.Requests.Retailers;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class UpdateRetailerProfileHandler : IRequestHandler<UpdateRetailerProfileCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public UpdateRetailerProfileHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(UpdateRetailerProfileCommand command, CancellationToken cancellationToken)
    {
        if (await _retailerService.GetRetailerProfileById(command.model.CompanyId) == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Retailer Profile record to update!");

        if (await _retailerService.UpdateRetailerProfile(command.model.Adapt<RetailerProfile>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}