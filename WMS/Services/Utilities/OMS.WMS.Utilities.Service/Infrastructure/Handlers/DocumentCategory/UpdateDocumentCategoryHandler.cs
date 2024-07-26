using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateDocumentCategoryHandler : IRequestHandler<UpdateDocumentCategoryCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateDocumentCategoryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateDocumentCategoryCommand command, CancellationToken cancellationToken)
    {
        var DocumentCategory = await _utilityService.GetDocumentCategoryById(command.model.Id);
        if (DocumentCategory == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Document Category record to update!");

        command.model.Created = DocumentCategory.Created;
        command.model.CreatedBy = DocumentCategory.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateDocumentCategory(command.model.Adapt<DocumentCategory>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}