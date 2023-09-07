using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.Warehouses;

namespace OMS.WMS.WareHouse.Service.Handlers.Warehouses;

public class GetWarehousesByCompanyIdHandler : IRequestHandler<GetWarehousesByCompanyIdQuery, OMSResponse>
{
    private readonly IWarehouseService _warehouseService;
    public GetWarehousesByCompanyIdHandler(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    public async Task<OMSResponse> Handle(GetWarehousesByCompanyIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _warehouseService.GetWarehousesByCompanyId(request.Page, request.PageSize, request.CompanyId);
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<WarehouseDto>>());
    }
}