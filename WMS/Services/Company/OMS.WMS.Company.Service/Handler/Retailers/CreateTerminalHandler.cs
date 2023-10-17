using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using FluentValidation.Results;
using Mapster;
using OMS.WMS.Company.Data.Requests.Retailer;
using OMS.WMS.Company.Data.Validators.Retailers;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class CreateTerminalHandler : IRequestHandler<CreateTerminalCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public CreateTerminalHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(CreateTerminalCommand request, CancellationToken cancellationToken)
    {
        var createTerminal = request.CreateTerminalRequest;
        var validationResult = ValidateRequest(request.CreateTerminalRequest);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var result = await _retailerService.GetTerminalByTerminalNumber(createTerminal.TerminalNumber);

        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(result).Adapt<RetailerTerminalDto>(), CustomResponseMessages.AlreadyExists("Terminal"));
     
        var response = await _retailerService.CreateTerminal(createTerminal.Adapt<RetailerTerminal>());
        if (response.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.CreatedResponse(JsonConverterExtension.ReformedJson(result).Adapt<RetailerTerminalDto>());
    }

    private static ValidationResult ValidateRequest(CreateTerminalRequest createTerminalRequest)
   => new CreateTerminalRequestValidator().Validate(createTerminalRequest);
}