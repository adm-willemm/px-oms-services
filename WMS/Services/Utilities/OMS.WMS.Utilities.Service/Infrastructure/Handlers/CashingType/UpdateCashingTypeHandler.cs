using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateCashingTypeHandler : IRequestHandler<UpdateCashingTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateCashingTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateCashingTypeCommand command, CancellationToken cancellationToken)
    {
        var CashingType = await _utilityService.GetCashingTypeById(command.model.Id);
        if (CashingType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Cashing Type record to update!");

        command.model.Created = CashingType.Created;
        command.model.CreatedBy = CashingType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateCashingType(command.model.Adapt<CashingType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}