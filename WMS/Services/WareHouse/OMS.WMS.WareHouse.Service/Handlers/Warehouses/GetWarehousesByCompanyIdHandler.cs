using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Responses.Warehouses;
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
        var response = await _warehouseService.GetWarehousesByCompanyId(request.PaginationModel, request.CompanyId);
        return OMSResponse.CustomExistsResponse(new WarehouseListResponse
        {
            Warehouses = response.EntityData?.Adapt<List<WarehouseDto>>(),
            CurrentPage = request.PaginationModel.Page,
            PageSize = request.PaginationModel.PageSize,
            TotalPages = (int)Math.Ceiling(response.TotalCount / (double)request.PaginationModel.PageSize)
        });
    }
}