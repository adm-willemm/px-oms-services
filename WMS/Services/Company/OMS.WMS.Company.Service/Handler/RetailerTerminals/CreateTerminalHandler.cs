using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Data.Validators.Retailers;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.RetailerTerminals;

public class CreateTerminalHandler : IRequestHandler<CreateTerminalCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public CreateTerminalHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(CreateTerminalCommand command, CancellationToken cancellationToken)
    {
        var validationResult = new CreateTerminalRequestValidator().Validate(command.model);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var instance = await _retailerService.GetRetailerTerminalByTerminalNumber(command.model.TerminalNumber);
        if (instance != null)
            return OMSResponse.CustomExistsResponse(instance.Adapt<RetailerTerminalDto>(), CustomResponseMessages.AlreadyExists("Terminal"));

        instance = await _retailerService.CreateRetailerTerminal(command.model.Adapt<RetailerTerminal>());
        if (instance != null)
            return OMSResponse.SuccessResponse(instance.Adapt<RetailerTerminalDto>());

        return OMSResponse.CustomResponse(false);
    }
}