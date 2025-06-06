using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.FleetManagement.Service.Handlers.Vehicles;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Service.Commands.Vehicles;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;

public class UpdateVehicleHandler : IRequestHandler<UpdateVehicleCommand, OMSResponse>
{
    private readonly IVehicleService _vehicleService;
    public UpdateVehicleHandler(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    public async Task<OMSResponse> Handle(UpdateVehicleCommand request, CancellationToken cancellationToken)
    {

        var existingVehicle = await _vehicleService.GetVehicleById(request.vehicleDto.Id);
        if (existingVehicle == null)
            return OMSResponse.CustomExistsResponse(request.vehicleDto, "Could not find existing Vehicle record to update!");

        request.vehicleDto.Created = existingVehicle.Created;
        request.vehicleDto.CreatedBy = existingVehicle.CreatedBy;


        if (!await _vehicleService.UpdateVehicle(request.vehicleDto.Adapt<Vehicle>()))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(request.vehicleDto);
    }
}