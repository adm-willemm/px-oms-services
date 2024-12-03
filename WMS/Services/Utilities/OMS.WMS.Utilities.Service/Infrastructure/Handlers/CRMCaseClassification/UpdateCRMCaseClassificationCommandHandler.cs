using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateCRMCaseClassificationCommandHandler : IRequestHandler<UpdateCRMCaseClassificationCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateCRMCaseClassificationCommandHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateCRMCaseClassificationCommand command, CancellationToken cancellationToken)
    {
        var crmCaseClassification = await _utilityService.GetCRMCaseClassificationByReporterTypeIdAndRequestTypeIdAndCategoryIdAndChannelIdAsync(command.model.CaseReporterTypeId, command.model.CaseRequestTypeId,
            command.model.CaseCategoryId, command.model.CaseChannelId);
        if (crmCaseClassification == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find CRM Case Reporter Type, Request Type, Category and Channel Classification Configuration record to update!");

        command.model.Created = crmCaseClassification.Created;
        command.model.CreatedBy = crmCaseClassification.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateCRMCaseClassificationAsync(command.model.Adapt<CRMCaseClassification>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}