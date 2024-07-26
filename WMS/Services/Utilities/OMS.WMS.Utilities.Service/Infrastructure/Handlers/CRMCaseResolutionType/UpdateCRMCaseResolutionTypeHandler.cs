using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateCRMCaseResolutionTypeHandler : IRequestHandler<UpdateCRMCaseResolutionTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateCRMCaseResolutionTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateCRMCaseResolutionTypeCommand command, CancellationToken cancellationToken)
    {
        var CRMCaseResolutionType = await _utilityService.GetCRMCaseResolutionTypeById(command.model.Id);
        if (CRMCaseResolutionType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find CRM Case Resolution Type record to update!");

        command.model.Created = CRMCaseResolutionType.Created;
        command.model.CreatedBy = CRMCaseResolutionType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateCRMCaseResolutionType(command.model.Adapt<CRMCaseResolutionType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}