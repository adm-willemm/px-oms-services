using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using FluentValidation.Results;
using Mapster;
using OMS.WMS.Company.Data.Requests.Retailers;
using OMS.WMS.Company.Data.Validators.Retailers;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class UpdateTerminalHandler : IRequestHandler<UpdateTerminalCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public UpdateTerminalHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService; 
    }

    public async Task<OMSResponse> Handle(UpdateTerminalCommand request, CancellationToken cancellationToken)
    {
        var terminalRequest = request.UpdateTerminalRequest;
        var validationResult = ValidateRequest(terminalRequest);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var result =  await _retailerService.GetTerminalByRetailerTellerId(terminalRequest.RetailerTellerId);
        if (result.IsNull())
            return OMSResponse.CustomExistsResponse(result);

        result = ToRetailerTerminal(result, terminalRequest);
        if (!await _retailerService.UpdateTerminal(result))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(result.Adapt<RetailerTerminalDto>());
    }

    private static ValidationResult ValidateRequest(UpdateTerminalRequest updateTerminalRequest)
    => new UpdateTerminalRequestValidator().Validate(updateTerminalRequest);

    private RetailerTerminal ToRetailerTerminal(RetailerTerminal retailerTerminal, UpdateTerminalRequest updateTerminalRequest)
    {
        retailerTerminal.TerminalTypeId = updateTerminalRequest.TerminalTypeId;
        retailerTerminal.TerminalNumber = updateTerminalRequest.TerminalNumber;
        retailerTerminal.TemplateName = updateTerminalRequest.TemplateName;
        retailerTerminal.FinancialClass = updateTerminalRequest.FinancialClass;
        retailerTerminal.CommisionClass = updateTerminalRequest.CommisionClass;
        return retailerTerminal;
    }
}
