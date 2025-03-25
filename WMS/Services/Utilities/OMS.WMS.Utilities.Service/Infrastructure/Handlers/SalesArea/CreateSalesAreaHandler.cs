using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateSalesAreaHandler : IRequestHandler<CreateSalesAreaCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateSalesAreaHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateSalesAreaCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetSalesAreaByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Sales Area already exists!");

        var existing = await _utilityService.GetSalesAreaByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Sales Area already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateSalesArea(command.model.Adapt<SalesArea>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}