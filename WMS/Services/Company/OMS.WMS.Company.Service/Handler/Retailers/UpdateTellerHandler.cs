using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class UpdateTellerHandler : IRequestHandler<UpdateTellerCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public UpdateTellerHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(UpdateTellerCommand request, CancellationToken cancellationToken)
    {
        var tellerRequest = request.UpdateTellerRequest;
        var tellerResponse = await _retailerService.GetTellerById(tellerRequest.TellerId, tellerRequest.RetailerId);
        if (tellerResponse.IsNull())
            return OMSResponse.CustomExistsResponse(tellerResponse);

        tellerResponse.TellerNumber = tellerRequest.TellerNumber;
        tellerResponse.TellerType = tellerRequest.TellerType;
        tellerResponse.TemplateName = tellerRequest.TemplateName;
        tellerResponse.DefaultLangCode = tellerRequest.DefaultLangCode;
        tellerResponse.FinancialClass = tellerRequest.FinancialClass;
        tellerResponse.IsSST = tellerRequest.IsSST;


        if (!await _retailerService.UpdateTeller(tellerResponse))
            return OMSResponse.CustomResponse(false, message: RetailerServiceCustomMessages.TellerNotUpdated);
        return OMSResponse.SuccessResponse(tellerResponse);
    }
}