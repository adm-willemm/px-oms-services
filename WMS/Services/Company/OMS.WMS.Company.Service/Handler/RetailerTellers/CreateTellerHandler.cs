using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.RetailerTellers;

public class CreateTellerHandler : IRequestHandler<CreateTellerCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public CreateTellerHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(CreateTellerCommand command, CancellationToken cancellationToken)
    {
        var instance = await _retailerService.GetRetailerTellerByTellerNumber(command.model.TellerNumber);
        if (instance != null)
            return OMSResponse.CustomResponse(false, instance.Adapt<RetailerTellerDto>(), "Retailer Teller already exists!");

        var model = command.model.Adapt<RetailerTeller>();
        model.Id = Guid.NewGuid();
        model.TellerNumber = command.model.RetailerId;

        for (int i = command.model.FromId; i <= command.model.ToId; i++)
        {

            if (i.ToString().Length < 2)
            {
                var item = await _retailerService.GetRetailerTellerByTellerNumber(command.model.RetailerId + "0" + i);
                if (item == null)
                {
                    model.Id = Guid.NewGuid();
                    model.TellerNumber = command.model.RetailerId + "0" + i;
                    instance = await _retailerService.CreateRetailerTeller(model);
                }
                else
                {
                    return OMSResponse.CustomResponse(false, instance.Adapt<RetailerTellerDto>(), CustomResponseMessages.AlreadyExists("Teller: " + command.model.RetailerId + "0" + i));
                }
            }
            else
            {
                var item = await _retailerService.GetRetailerTellerByTellerNumber(command.model.RetailerId + i);
                if (item == null)
                {
                    model.Id = Guid.NewGuid();
                    model.TellerNumber = command.model.RetailerId + i;
                    instance = await _retailerService.CreateRetailerTeller(model);
                }
                else
                {
                    return OMSResponse.CustomResponse(false, instance.Adapt<RetailerTellerDto>(), CustomResponseMessages.AlreadyExists("Teller: " + command.model.RetailerId + i));
                }
            }
        }

        if (instance != null)
            return OMSResponse.SuccessResponse(instance.Adapt<RetailerTellerDto>());
        else
            return OMSResponse.CustomResponse(true, message: "All items have been created already");
    }
}