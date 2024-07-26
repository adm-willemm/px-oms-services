using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateCurrencyHandler : IRequestHandler<UpdateCurrencyCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateCurrencyHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateCurrencyCommand command, CancellationToken cancellationToken)
    {
        var Currency = await _utilityService.GetCurrencyById(command.model.Id);
        if (Currency == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Currency record to update!");

        command.model.Created = Currency.Created;
        command.model.CreatedBy = Currency.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateCurrency(command.model.Adapt<Currency>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}