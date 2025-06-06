using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehiclesFuel;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Service.Commands.Vehicles;
using OMS.WMS.FleetManagement.Service.Commands.VehiclesFuel;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;

public class UpdateVehicleFuelHandler : IRequestHandler<UpdateVehicleFuelCommand, OMSResponse>
{
    private readonly IVehicleFuelService _vehicleFuelService;
    public UpdateVehicleFuelHandler(IVehicleFuelService vehicleFuelService)
    {
        _vehicleFuelService = vehicleFuelService;
    }

    public async Task<OMSResponse> Handle(UpdateVehicleFuelCommand request, CancellationToken cancellationToken)
    {

        var existingVehicleFuel = await _vehicleFuelService.GetVehicleFuelById(request.vehicleFuelDto.Id);
        if (existingVehicleFuel == null)
            return OMSResponse.CustomExistsResponse(request.vehicleFuelDto, "Could not find existing Vehicle Fuel record to update!");

        request.vehicleFuelDto.Created = existingVehicleFuel.Created;
        request.vehicleFuelDto.CreatedBy = existingVehicleFuel.CreatedBy;


        if (!await _vehicleFuelService.UpdateVehicleFuel(request.vehicleFuelDto.Adapt<VehicleFuel>()))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(request.vehicleFuelDto);
    }
}