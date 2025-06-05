using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.FleetManagement.Service.Handlers.Vehicles;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Service.Commands.Vehicles;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;

public class CreateVehicleHandler : IRequestHandler<CreateVehicleCommand, OMSResponse>
{
    private readonly IVehicleService _vehicleService;
    public CreateVehicleHandler(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    public async Task<OMSResponse> Handle(CreateVehicleCommand request, CancellationToken cancellationToken)
    {
        var createVehicleResponse = await _vehicleService.CreateVehicle(request.vehicleDto.Adapt<Vehicle>());
        if (createVehicleResponse.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.CreatedResponse(createVehicleResponse);
    }
}