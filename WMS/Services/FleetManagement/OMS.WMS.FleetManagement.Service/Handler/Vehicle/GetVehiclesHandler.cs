using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;
using OMS.WMS.FleetManagement.Service.Query.Vehicles;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.FleetManagement.Service.Handlers.Vehicles;

public class GetVehiclesHandler : IRequestHandler<GetAllVehiclesQuery, OMSResponse>
{
    private readonly IVehicleService _vehicleService;
    public GetVehiclesHandler(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    public async Task<OMSResponse> Handle(GetAllVehiclesQuery request, CancellationToken cancellationToken)
    {
        var data = await _vehicleService.GetAllVehicles(request.pagination, request.filter);
        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Data = data.EntityData,
                        CurrentPage = request.pagination.Page,
                        PageSize = request.pagination.PageSize,
                        OrderBy = request.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(data.TotalCount / (double)request.pagination.PageSize)
                    });
    }
}