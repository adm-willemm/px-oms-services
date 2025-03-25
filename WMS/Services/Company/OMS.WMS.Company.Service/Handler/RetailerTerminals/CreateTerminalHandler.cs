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
            return OMSResponse.CustomResponse(false, instance.Adapt<RetailerTerminalDto>(), CustomResponseMessages.AlreadyExists("Terminal"));

        var model = command.model.Adapt<RetailerTerminal>();        

        for (int i = command.model.FromId; i <= command.model.ToId; i++)
        {

            if (i.ToString().Length < 2)
            {
                var item = await _retailerService.GetRetailerTerminalByTerminalNumber(command.model.RetailerId + "0" + i);
                if (item == null)
                {
                    model.Id = Guid.NewGuid();
                    model.TerminalNumber = command.model.RetailerId + "0" + i;
                    instance = await _retailerService.CreateRetailerTerminal(model);
                }
                else
                {
                    return OMSResponse.CustomResponse(false, instance.Adapt<RetailerTerminalDto>(), CustomResponseMessages.AlreadyExists("Terminal: " + command.model.RetailerId + "0" + i));
                }
            }
            else
            {
                var item = await _retailerService.GetRetailerTerminalByTerminalNumber(command.model.RetailerId + i);
                if (item == null)
                {
                    model.Id = Guid.NewGuid();
                    model.TerminalNumber = command.model.RetailerId + i;
                    instance = await _retailerService.CreateRetailerTerminal(model);
                }
                else
                {
                    return OMSResponse.CustomResponse(false, instance.Adapt<RetailerTerminalDto>(), CustomResponseMessages.AlreadyExists("Terminal: " + command.model.RetailerId + i));
                }                
            }                                        
        }

        if (instance != null)
            return OMSResponse.SuccessResponse(instance.Adapt<RetailerTerminalDto>());
        else
            return OMSResponse.CustomResponse(true, message: "All items have been created already");
    }
}