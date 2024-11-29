using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateCRMCaseClassificationChannelCategoryCommandHandler : IRequestHandler<UpdateCRMCaseClassificationChannelCategoryCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateCRMCaseClassificationChannelCategoryCommandHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateCRMCaseClassificationChannelCategoryCommand command, CancellationToken cancellationToken)
    {
        var channelCategoryClassification = await _utilityService.GetCRMCaseClassificationChannelCategoryAsyncByChannelIdAndCategoryId(command.model.ChannelId, command.model.CaseCategoryId);
        if (channelCategoryClassification == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find CRM Case Channel and Category Classification Configuration record to update!");

        command.model.Created = channelCategoryClassification.Created;
        command.model.CreatedBy = channelCategoryClassification.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateCRMCaseClassificationChannelCategoryAsync(command.model.Adapt<CRMCaseClassificationChannelCategory>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}