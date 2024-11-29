using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateCRMCaseClassificationCategoryRequestTypeCommandHandler : IRequestHandler<CreateCRMCaseClassificationCategoryRequestTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateCRMCaseClassificationCategoryRequestTypeCommandHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateCRMCaseClassificationCategoryRequestTypeCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetCRMCaseClassificationCategoryRequestTypeAsyncByCategoryIdAndRequestTypeId(command.model.CaseCategoryId, command.model.CaseRequestTypeId);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "CRM Case Category and Request Type Classification Configuration already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateCRMCaseClassificationCategoryRequestTypeAsync(command.model.Adapt<CRMCaseClassificationCategoryRequestType>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}