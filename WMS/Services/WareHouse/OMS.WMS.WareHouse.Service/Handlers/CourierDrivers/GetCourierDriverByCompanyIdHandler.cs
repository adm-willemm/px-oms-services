using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.CourierDrivers;

namespace OMS.WMS.WareHouse.Service.Handlers.CourierDrivers;

public class GetCourierDriverByCompanyIdHandler : IRequestHandler<GetCourierDriverByCompanyIdQuery, OMSResponse>
{
    private readonly ICourierDriverService _courierDriverService;
    public GetCourierDriverByCompanyIdHandler(ICourierDriverService courierDriverService)
    {
        _courierDriverService = courierDriverService;  
    }

    public async Task<OMSResponse> Handle(GetCourierDriverByCompanyIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _courierDriverService.GetCourierDriverByCompanyId(request.CompanyId);
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);
        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<CourierDriverDto>>());
    }
}
