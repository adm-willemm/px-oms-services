using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateTemplateNameHandler : IRequestHandler<UpdateTemplateNameCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateTemplateNameHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateTemplateNameCommand command, CancellationToken cancellationToken)
    {
        var TemplateName = await _utilityService.GetTemplateNameById(command.model.Id);
        if (TemplateName == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Template Name record to update!");

        command.model.Created = TemplateName.Created;
        command.model.CreatedBy = TemplateName.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateTemplateName(command.model.Adapt<TemplateName>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}