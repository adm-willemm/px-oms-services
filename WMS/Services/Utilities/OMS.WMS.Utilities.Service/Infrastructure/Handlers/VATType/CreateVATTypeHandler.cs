using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateVATTypeHandler : IRequestHandler<CreateVATTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateVATTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateVATTypeCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetVATTypeByName(command.model.Name);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "VAT Type already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateVATType(command.model.Adapt<VATType>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}