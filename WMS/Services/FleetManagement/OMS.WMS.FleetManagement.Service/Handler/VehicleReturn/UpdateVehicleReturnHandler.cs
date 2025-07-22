using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehiclesReturn;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Service.Commands.Vehicles;
using OMS.WMS.FleetManagement.Service.Commands.VehiclesReturn;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;

public class UpdateVehicleReturnHandler : IRequestHandler<UpdateVehicleReturnCommand, OMSResponse>
{
    private readonly IVehicleReturnService _vehicleReturnService;
    public UpdateVehicleReturnHandler(IVehicleReturnService vehicleReturnService)
    {
        _vehicleReturnService = vehicleReturnService;
    }

    public async Task<OMSResponse> Handle(UpdateVehicleReturnCommand request, CancellationToken cancellationToken)
    {

        var existingVehicleReturn = await _vehicleReturnService.GetVehicleReturnById(request.vehicleReturnDto.Id);
        if (existingVehicleReturn == null)
            return OMSResponse.CustomExistsResponse(request.vehicleReturnDto, "Could not find existing Vehicle Return record to update!");

        request.vehicleReturnDto.Created = existingVehicleReturn.Created;
        request.vehicleReturnDto.CreatedBy = existingVehicleReturn.CreatedBy;


        if (!await _vehicleReturnService.UpdateVehicleReturn(request.vehicleReturnDto.Adapt<VehicleReturn>()))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(request.vehicleReturnDto);
    }
}