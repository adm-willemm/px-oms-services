using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateCRMCaseRequestTypeHandler : IRequestHandler<UpdateCRMCaseRequestTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateCRMCaseRequestTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateCRMCaseRequestTypeCommand command, CancellationToken cancellationToken)
    {
        var CRMCaseRequestType = await _utilityService.GetCRMCaseRequestTypeById(command.model.Id);
        if (CRMCaseRequestType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find CRM Case Request Type record to update!");

        command.model.Created = CRMCaseRequestType.Created;
        command.model.CreatedBy = CRMCaseRequestType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateCRMCaseRequestType(command.model.Adapt<CRMCaseRequestType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}