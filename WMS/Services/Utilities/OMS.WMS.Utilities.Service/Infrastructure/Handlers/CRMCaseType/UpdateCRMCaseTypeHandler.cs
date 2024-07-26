using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateCRMCaseTypeHandler : IRequestHandler<UpdateCRMCaseTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateCRMCaseTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateCRMCaseTypeCommand command, CancellationToken cancellationToken)
    {
        var CRMCaseType = await _utilityService.GetCRMCaseTypeById(command.model.Id);
        if (CRMCaseType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find CRM Case Type record to update!");

        command.model.Created = CRMCaseType.Created;
        command.model.CreatedBy = CRMCaseType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateCRMCaseType(command.model.Adapt<CRMCaseType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}