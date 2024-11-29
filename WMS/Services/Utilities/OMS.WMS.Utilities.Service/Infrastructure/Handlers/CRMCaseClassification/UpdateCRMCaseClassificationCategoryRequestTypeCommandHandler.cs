using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateCRMCaseClassificationCategoryRequestTypeCommandHandler : IRequestHandler<UpdateCRMCaseClassificationCategoryRequestTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateCRMCaseClassificationCategoryRequestTypeCommandHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateCRMCaseClassificationCategoryRequestTypeCommand command, CancellationToken cancellationToken)
    {
        var categoryRequestTypeClassification = await _utilityService.GetCRMCaseClassificationCategoryRequestTypeAsyncByCategoryIdAndRequestTypeId(command.model.CaseCategoryId, command.model.CaseRequestTypeId);
        if (categoryRequestTypeClassification == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find CRM Case Category and Request Type Classification Configuration record to update!");

        command.model.Created = categoryRequestTypeClassification.Created;
        command.model.CreatedBy = categoryRequestTypeClassification.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateCRMCaseClassificationCategoryRequestTypeAsync(command.model.Adapt<CRMCaseClassificationCategoryRequestType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}