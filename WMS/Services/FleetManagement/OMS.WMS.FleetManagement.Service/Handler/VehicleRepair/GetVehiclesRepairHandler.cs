using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;
using OMS.WMS.FleetManagement.Service.Query.Vehicles;
using OMS.WMS.FleetManagement.Service.Query.VehiclesAllocation;
using OMS.WMS.FleetManagement.Service.Query.VehicleRepair;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehicleRepair;

public class GetVehiclesRepairHandler : IRequestHandler<GetAllVehiclesRepairQuery, OMSResponse>
{
    private readonly IVehicleRepairService _vehicleRepairService;
    public GetVehiclesRepairHandler(IVehicleRepairService vehicleRepairService)
    {
        _vehicleRepairService = vehicleRepairService;
    }

    public async Task<OMSResponse> Handle(GetAllVehiclesRepairQuery request, CancellationToken cancellationToken)
    {
        var data = await _vehicleRepairService.GetAllVehiclesRepair(request.pagination, request.filter);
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