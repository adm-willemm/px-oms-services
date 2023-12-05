using Mapster;
using OMS.WMS.Company.Data.Validators.Retailers;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.RetailerTerminals;

public class UpdateTerminalHandler : IRequestHandler<UpdateTerminalCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public UpdateTerminalHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(UpdateTerminalCommand command, CancellationToken cancellationToken)
    {
        var validationResult = new UpdateTerminalRequestValidator().Validate(command.model);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        if (await _retailerService.GetRetailerTerminalById(command.model.Id) == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Retailer Terminal record to update!");

        if(await _retailerService.UpdateRetailerTerminal(command.model.Adapt<RetailerTerminal>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}
