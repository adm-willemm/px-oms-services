using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetStockTicketTypeByIdHandler : IRequestHandler<GetStockTicketTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetStockTicketTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetStockTicketTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetStockTicketTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<StockTicketTypeDto>());
    }
}