using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateStockTicketTypeHandler : IRequestHandler<CreateStockTicketTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateStockTicketTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateStockTicketTypeCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetStockTicketTypeByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Stock Ticket Type already exists!");

        var existing = await _utilityService.GetStockTicketTypeByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Stock Ticket Type already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateStockTicketType(command.model.Adapt<StockTicketType>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}