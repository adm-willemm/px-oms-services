using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateStockTicketTypeHandler : IRequestHandler<UpdateStockTicketTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateStockTicketTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateStockTicketTypeCommand command, CancellationToken cancellationToken)
    {
        var StockTicketType = await _utilityService.GetStockTicketTypeById(command.model.Id);
        if (StockTicketType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Stock Ticket Type record to update!");

        command.model.Created = StockTicketType.Created;
        command.model.CreatedBy = StockTicketType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateStockTicketType(command.model.Adapt<StockTicketType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}