using BuildingBlocks.Domain.Models;
using Mapster;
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
        var couriers = await _courierService.GetAllCouriers(request.Page, request.PageSize);
        if (couriers?.Count() < 1)
            return OMSResponse.CustomExistsResponse(couriers);

        return OMSResponse.SuccessResponse(couriers?.Adapt<IEnumerable<CourierDto>>());
    }
}