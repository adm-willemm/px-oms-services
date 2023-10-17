using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class CreateTellerHandler : IRequestHandler<CreateTellerCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public CreateTellerHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(CreateTellerCommand request, CancellationToken cancellationToken)
    {
        var createTellerRequest = request.CreateTellerRequest;
        var retailer = await _retailerService.GetRetailerById(createTellerRequest.RetailerId);
        if (retailer.IsNull())
            return OMSResponse.CustomExistsResponse(retailer, CustomResponseMessages.NotFound("Retailer Profile"));
        
        var result = await _retailerService.GetTellerByTellerNumber(createTellerRequest.TellerNumber);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(result).Adapt<RetailerTellerDto>(), CustomResponseMessages.AlreadyExists("Teller"));
        
        var response = await _retailerService.CreateTeller(createTellerRequest, createTellerRequest.RetailerId);
        if (response.IsNull())
            return OMSResponse.CustomResponse(false);

        return OMSResponse.CreatedResponse(JsonConverterExtension.ReformedJson(result).Adapt<RetailerTellerDto>());
    }
}