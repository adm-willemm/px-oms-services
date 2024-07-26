using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdatePaymentMethodHandler : IRequestHandler<UpdatePaymentMethodCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdatePaymentMethodHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdatePaymentMethodCommand command, CancellationToken cancellationToken)
    {
        var PaymentMethod = await _utilityService.GetPaymentMethodById(command.model.Id);
        if (PaymentMethod == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Payment Method record to update!");

        command.model.Created = PaymentMethod.Created;
        command.model.CreatedBy = PaymentMethod.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdatePaymentMethod(command.model.Adapt<PaymentMethod>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}