using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateApprovalTypeHandler : IRequestHandler<UpdateApprovalTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateApprovalTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateApprovalTypeCommand command, CancellationToken cancellationToken)
    {
        var ApprovalType = await _utilityService.GetApprovalTypeById(command.model.Id);
        if (ApprovalType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Approval Type record to update!");

        command.model.Created = ApprovalType.Created;
        command.model.CreatedBy = ApprovalType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateApprovalType(command.model.Adapt<ApprovalType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}