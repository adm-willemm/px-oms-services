using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateFinancialClassHandler : IRequestHandler<UpdateFinancialClassCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateFinancialClassHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateFinancialClassCommand command, CancellationToken cancellationToken)
    {
        var FinancialClass = await _utilityService.GetFinancialClassById(command.model.Id);
        if (FinancialClass == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Financial Class record to update!");

        command.model.Created = FinancialClass.Created;
        command.model.CreatedBy = FinancialClass.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateFinancialClass(command.model.Adapt<FinancialClass>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}