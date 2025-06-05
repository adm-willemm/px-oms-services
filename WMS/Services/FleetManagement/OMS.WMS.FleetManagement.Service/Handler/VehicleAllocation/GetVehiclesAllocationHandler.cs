using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;
using OMS.WMS.FleetManagement.Service.Query.Vehicles;
using OMS.WMS.FleetManagement.Service.Query.VehiclesAllocation;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehiclesAllocation;

public class GetVehiclesAllocationHandler : IRequestHandler<GetAllVehiclesAllocationQuery, OMSResponse>
{
    private readonly IVehicleAllocationService _vehicleAllocationService;
    public GetVehiclesAllocationHandler(IVehicleAllocationService vehicleAllocationService)
    {
        _vehicleAllocationService = vehicleAllocationService;
    }

    public async Task<OMSResponse> Handle(GetAllVehiclesAllocationQuery request, CancellationToken cancellationToken)
    {
        var data = await _vehicleAllocationService.GetAllVehiclesAllocation(request.pagination, request.filter);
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