using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateDocumentTypeHandler : IRequestHandler<UpdateDocumentTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateDocumentTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateDocumentTypeCommand command, CancellationToken cancellationToken)
    {
        var DocumentType = await _utilityService.GetDocumentTypeById(command.model.Id);
        if (DocumentType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Document Type record to update!");

        command.model.Created = DocumentType.Created;
        command.model.CreatedBy = DocumentType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateDocumentType(command.model.Adapt<DocumentType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}