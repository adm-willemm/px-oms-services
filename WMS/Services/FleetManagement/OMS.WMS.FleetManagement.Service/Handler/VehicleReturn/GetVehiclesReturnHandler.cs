using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;
using OMS.WMS.FleetManagement.Service.Query.Vehicles;
using OMS.WMS.FleetManagement.Service.Query.VehiclesReturn;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehiclesReturn;

public class GetVehiclesReturnHandler : IRequestHandler<GetAllVehiclesReturnQuery, OMSResponse>
{
    private readonly IVehicleReturnService _vehicleReturnService;
    public GetVehiclesReturnHandler(IVehicleReturnService vehicleReturnService)
    {
        _vehicleReturnService = vehicleReturnService;
    }

    public async Task<OMSResponse> Handle(GetAllVehiclesReturnQuery request, CancellationToken cancellationToken)
    {
        var data = await _vehicleReturnService.GetAllVehiclesReturn(request.pagination, request.filter);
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