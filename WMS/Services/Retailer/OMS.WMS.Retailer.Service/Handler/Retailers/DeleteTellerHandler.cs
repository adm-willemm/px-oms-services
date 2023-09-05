using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Retailer.Service.Command.Retailer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            return OMSResponse.CustomExistsResponse(tellerResponse);

        tellerResponse.IsDeleted = true;
        tellerResponse.IsActive = false;

        if (!await _retailerService.UpdateTeller(tellerResponse))
            return OMSResponse.CustomResponse(false, message: RetailerServiceCustomMessages.TellerNotUpdated);
        return OMSResponse.SuccessResponse(tellerResponse);
    }
}
