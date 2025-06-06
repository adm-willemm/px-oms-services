using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;
using OMS.WMS.FleetManagement.Service.Query.Vehicles;
using OMS.WMS.FleetManagement.Service.Query.VehiclesFuel;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehiclesFuel;

public class GetVehiclesFuelHandler : IRequestHandler<GetAllVehiclesFuelQuery, OMSResponse>
{
    private readonly IVehicleFuelService _vehicleFuelService;
    public GetVehiclesFuelHandler(IVehicleFuelService vehicleFuelService)
    {
        _vehicleFuelService = vehicleFuelService;
    }

    public async Task<OMSResponse> Handle(GetAllVehiclesFuelQuery request, CancellationToken cancellationToken)
    {
        var data = await _vehicleFuelService.GetAllVehiclesFuel(request.pagination, request.filter);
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