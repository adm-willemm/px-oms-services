using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateCommissionClassHandler : IRequestHandler<UpdateCommissionClassCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateCommissionClassHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateCommissionClassCommand command, CancellationToken cancellationToken)
    {
        var CommissionClass = await _utilityService.GetCommissionClassById(command.model.Id);
        if (CommissionClass == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Commission Class record to update!");

        command.model.Created = CommissionClass.Created;
        command.model.CreatedBy = CommissionClass.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateCommissionClass(command.model.Adapt<CommissionClass>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}