using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using FluentValidation.Results;
using Mapster;
using OMS.WMS.Retailer.Data.Requests.Retailer;
using OMS.WMS.Retailer.Data.Validators.Retailers;
using OMS.WMS.Retailer.Service.Command.Retailer;
using OMS.WMS.Retailer.Data;

namespace OMS.WMS.Retailer.Service.Handler.Retailers;

public class CreateTerminalHandler : IRequestHandler<CreateTerminalCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public CreateTerminalHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(CreateTerminalCommand request, CancellationToken cancellationToken)
    {
        var validationResult = ValidateRequest(request.CreateTerminalRequest);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var result = await _retailerService.GetTerminalByTerminalNumber(request.CreateTerminalRequest.TerminalNumber);

        if (result.IsNotNull())
            return OMSResponse.CustomObjectExistsResponse(result.Adapt<RetailerTerminalDto>());

     
        var response = await _retailerService.CreateTerminal(request.CreateTerminalRequest.ToRetailerTerminalDto(request.RetailerId));
        if (response.IsNull())
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(response.Adapt<RetailerTerminalDto>());
    }

    private static ValidationResult ValidateRequest(CreateTerminalRequest createTerminalRequest)
   => new CreateTerminalRequestValidator().Validate(createTerminalRequest);
}