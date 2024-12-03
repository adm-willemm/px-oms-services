using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateCRMCaseClassificationCommandHandler : IRequestHandler<CreateCRMCaseClassificationCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateCRMCaseClassificationCommandHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateCRMCaseClassificationCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetCRMCaseClassificationByReporterTypeIdAndRequestTypeIdAndCategoryIdAndChannelIdAsync(command.model.CaseReporterTypeId, command.model.CaseRequestTypeId,
            command.model.CaseCategoryId, command.model.CaseChannelId);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "CRM Case Reporter Type, Request Type, Category and Channel Classification Configuration already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateCRMCaseClassificationAsync(command.model.Adapt<CRMCaseClassification>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}