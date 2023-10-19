using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.RetailerTellers;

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
            return OMSResponse.CustomExistsResponse(tellerResponse, CustomResponseMessages.NotFound("Teller"));

        tellerResponse.IsDeleted = true;
        tellerResponse.IsActive = false;

        var result = await _retailerService.UpdateTeller(tellerResponse);
        return OMSResponse.CustomResponse(result);
    }
}
