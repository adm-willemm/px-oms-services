using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateCRMCaseClassificationChannelCategoryCommandHandler : IRequestHandler<CreateCRMCaseClassificationChannelCategoryCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateCRMCaseClassificationChannelCategoryCommandHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateCRMCaseClassificationChannelCategoryCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetCRMCaseClassificationChannelCategoryAsyncByChannelIdAndCategoryId(command.model.ChannelId, command.model.CaseCategoryId);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "CRM Case Channel and Category Classification Configuration already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateCRMCaseClassificationChannelCategoryAsync(command.model.Adapt<CRMCaseClassificationChannelCategory>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}