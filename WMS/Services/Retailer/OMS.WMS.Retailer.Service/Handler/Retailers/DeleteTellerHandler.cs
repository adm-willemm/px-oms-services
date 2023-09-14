using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Retailer.Service.Command.Retailer;

namespace OMS.WMS.Retailer.Service.Handler.Retailers;

public class DeleteTellerHandler : IRequestHandler<DeleteTellerCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public DeleteTellerHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(DeleteTellerCommand request, CancellationToken cancellationToken)
    {
        var tellerResponse = await _retailerService.GetTellerById(request.TellerId, request.RetailerId);
        if (tellerResponse.IsNull())
            return OMSResponse.CustomExistsResponse(data: "Company/Teller Does not Exist");

        tellerResponse.IsDeleted = true;
        tellerResponse.IsActive = false;

        if (!await _retailerService.UpdateTeller(tellerResponse))
            return OMSResponse.CustomResponse(false, message: RetailerServiceCustomMessages.TellerNotUpdated);
        return OMSResponse.SuccessResponse(tellerResponse);
    }
}
