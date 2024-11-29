using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateCRMCaseClassificationReporterTypeChannelCommandHandler : IRequestHandler<CreateCRMCaseClassificationReporterTypeChannelCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateCRMCaseClassificationReporterTypeChannelCommandHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateCRMCaseClassificationReporterTypeChannelCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetCRMCaseClassificationReporterTypeChannelAsyncByReporterTypeIdAndChannelId(command.model.ReporterTypeId, command.model.ChannelId);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "CRM Case Reporter Type and Channel Classification Configuration already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateCRMCaseClassificationReporterTypeChannelAsync(command.model.Adapt<CRMCaseClassificationReporterTypeChannel>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}