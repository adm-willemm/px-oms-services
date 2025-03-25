using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateDocumentTypeHandler : IRequestHandler<CreateDocumentTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateDocumentTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateDocumentTypeCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetDocumentTypeByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Document Type already exists!");

        var existing = await _utilityService.GetDocumentTypeByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Document Type already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateDocumentType(command.model.Adapt<DocumentType>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}