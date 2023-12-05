using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.Couriers;

namespace OMS.WMS.WareHouse.Service.Handlers.Courier;

public class GetCourierByCompanyIdHandler : IRequestHandler<GetCourierByCompanyIdQuery, OMSResponse>
{
    private readonly ICourierService _courierService;
    public GetCourierByCompanyIdHandler(ICourierService courierService)
    {
        _courierService = courierService;  
    }

    public async Task<OMSResponse> Handle(GetCourierByCompanyIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _courierService.GetCourierByCompanyId(request.CompanyId);
        if (result.IsNull())
            return OMSResponse.CustomExistsResponse(result);
        return OMSResponse.SuccessResponse(result.Adapt<CourierDto>());
    }
}