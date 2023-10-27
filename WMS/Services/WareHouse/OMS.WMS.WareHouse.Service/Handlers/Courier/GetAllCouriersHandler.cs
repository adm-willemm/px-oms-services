using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Responses.Couriers;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.Couriers;

namespace OMS.WMS.WareHouse.Service.Handlers.Courier;

public class GetAllCouriersHandler : IRequestHandler<GetAllCouriersQuery, OMSResponse>
{
    private readonly ICourierService _courierService;
    public GetAllCouriersHandler(ICourierService courierService)
    {
        _courierService = courierService;
    }

    public async Task<OMSResponse> Handle(GetAllCouriersQuery request, CancellationToken cancellationToken)
    {
        var couriers = await _courierService.GetAllCouriers(request.PaginationModel);       
        return OMSResponse.CustomExistsResponse(new CourierListResponse
        {
            Couriers = couriers.EntityData?.Adapt<List<CourierDto>>(),
            CurrentPage = request.PaginationModel.Page,
            PageSize = request.PaginationModel.PageSize,
            TotalPages = (int)Math.Ceiling(couriers.TotalCount / (double)request.PaginationModel.PageSize)
        });
    }
}