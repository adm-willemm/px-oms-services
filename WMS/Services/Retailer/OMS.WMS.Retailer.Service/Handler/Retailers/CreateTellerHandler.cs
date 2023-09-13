using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Command.Retailer;

namespace OMS.WMS.Retailer.Service.Handler.Retailers;

public class CreateTellerHandler : IRequestHandler<CreateTellerCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public CreateTellerHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(CreateTellerCommand request, CancellationToken cancellationToken)
    {
        var retailer = await _retailerService.GetRetailerById(request.RetailerId);
        if (retailer.IsNull())
            return OMSResponse.CustomExistsResponse(retailer);
        var result = await _retailerService.GetTellerByTellerNumber(request.CreateTellerRequest.TellerNumber);

        if (result.IsNotNull())
            return OMSResponse.CustomObjectExistsResponse(result.Adapt<RetailerTellerDto>());
        var response = await _retailerService.CreateTeller(request.CreateTellerRequest, request.RetailerId);
        if (response.IsNull())
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(response.Adapt<RetailerTellerDto>());
    }
}