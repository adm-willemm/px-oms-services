using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.RetailerTellers;

//public class UpdateTellerStatusHandler : IRequestHandler<UpdateTellerStatusCommand, OMSResponse>
//{
//    private readonly IRetailerService _retailerService;
//    public UpdateTellerStatusHandler(IRetailerService retailerService)
//    {
//        _retailerService = retailerService;
//    }

//    public async Task<OMSResponse> Handle(UpdateTellerStatusCommand request, CancellationToken cancellationToken)
//    {
//        var tellerRequest = request.UpdateTellerStatusRequest;
//        var tellerResponse = await _retailerService.GetRetailerTellerById(tellerRequest.TellerId, tellerRequest.RetailerId);
//        if (tellerResponse.IsNull())
//            return OMSResponse.CustomExistsResponse(tellerResponse);

//        if (!tellerRequest.IsActive)
//            tellerResponse.IsDeleted = true;
//        tellerResponse.IsActive = tellerRequest.IsActive;

//        var result = await _retailerService.UpdateRetailerTeller(tellerResponse);
//        return OMSResponse.CustomResponse(result);
//    }
//}
