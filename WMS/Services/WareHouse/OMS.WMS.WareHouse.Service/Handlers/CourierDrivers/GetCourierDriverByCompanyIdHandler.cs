using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Responses.CourierDrivers;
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
        var response = await _courierDriverService.GetCourierDriverByCompanyId(request.PaginationModel, request.CompanyId);

        
        return OMSResponse.CustomExistsResponse(new CourierDriverListResponse
        {
            CourierDrivers = response.EntityData?.Adapt<List<CourierDriverDto>>(),
            CurrentPage = request.PaginationModel.Page,
            PageSize = request.PaginationModel.PageSize,
            TotalPages = (int)Math.Ceiling(response.TotalCount / (double)request.PaginationModel.PageSize)
        });
    }
}