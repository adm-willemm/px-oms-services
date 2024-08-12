using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateTemplateNameHandler : IRequestHandler<CreateTemplateNameCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateTemplateNameHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateTemplateNameCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetTemplateNameByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Template Name already exists!");

        var existing = await _utilityService.GetTemplateNameByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Template Name already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateTemplateName(command.model.Adapt<TemplateName>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}