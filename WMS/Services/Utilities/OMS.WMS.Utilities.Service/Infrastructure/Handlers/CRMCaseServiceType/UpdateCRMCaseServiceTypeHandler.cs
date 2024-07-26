using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateCRMCaseServiceTypeHandler : IRequestHandler<UpdateCRMCaseServiceTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateCRMCaseServiceTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateCRMCaseServiceTypeCommand command, CancellationToken cancellationToken)
    {
        var CRMCaseServiceType = await _utilityService.GetCRMCaseServiceTypeById(command.model.Id);
        if (CRMCaseServiceType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find CRM Case Service Type record to update!");

        command.model.Created = CRMCaseServiceType.Created;
        command.model.CreatedBy = CRMCaseServiceType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateCRMCaseServiceType(command.model.Adapt<CRMCaseServiceType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}