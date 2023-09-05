using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Retailer.Service.Command.Retailer;

namespace OMS.WMS.Retailer.Service.Handler.Retailers;

public class UpdateTellerStatusHandler : IRequestHandler<UpdateTellerStatusCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public UpdateTellerStatusHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService; 
    }

    public async Task<OMSResponse> Handle(UpdateTellerStatusCommand request, CancellationToken cancellationToken)
    {              
        var tellerResponse = await _retailerService.GetTellerById(request.TellerId, request.RetailerId);
        if (tellerResponse.IsNull())
            return OMSResponse.CustomExistsResponse(tellerResponse);

        if(request.UpdateTellerStatusRequest.IsActive)
        {
           tellerResponse.IsDeleted = true;
        }
        tellerResponse.IsActive = request.UpdateTellerStatusRequest.IsActive;

        if (!await _retailerService.UpdateTeller(tellerResponse))
            return OMSResponse.CustomResponse(false, message: RetailerServiceCustomMessages.TellerNotUpdated);
        return OMSResponse.SuccessResponse(tellerResponse);
    }
}