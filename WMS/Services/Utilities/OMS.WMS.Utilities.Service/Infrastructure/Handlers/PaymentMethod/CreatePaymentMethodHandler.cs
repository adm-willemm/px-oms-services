using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreatePaymentMethodHandler : IRequestHandler<CreatePaymentMethodCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreatePaymentMethodHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreatePaymentMethodCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetPaymentMethodByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Payment Method already exists!");

        var existing = await _utilityService.GetPaymentMethodByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Payment Method already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreatePaymentMethod(command.model.Adapt<PaymentMethod>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}