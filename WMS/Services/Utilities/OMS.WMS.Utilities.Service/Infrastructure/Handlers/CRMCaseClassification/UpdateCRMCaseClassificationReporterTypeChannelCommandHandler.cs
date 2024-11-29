using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateCRMCaseClassificationReporterTypeChannelCommandHandler : IRequestHandler<UpdateCRMCaseClassificationReporterTypeChannelCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateCRMCaseClassificationReporterTypeChannelCommandHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateCRMCaseClassificationReporterTypeChannelCommand command, CancellationToken cancellationToken)
    {
        var reporterTypeChannelClassification = await _utilityService.GetCRMCaseClassificationReporterTypeChannelAsyncByReporterTypeIdAndChannelId(command.model.ReporterTypeId, command.model.ChannelId);
        if (reporterTypeChannelClassification == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find CRM Case Reporter Type and Channel Classification Configuration record to update!");

        command.model.Created = reporterTypeChannelClassification.Created;
        command.model.CreatedBy = reporterTypeChannelClassification.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateCRMCaseClassificationReporterTypeChannelAsync(command.model.Adapt<CRMCaseClassificationReporterTypeChannel>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}