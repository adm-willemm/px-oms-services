using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehiclesReturn;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Service.Commands.VehiclesReturn;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;

public class CreateVehicleReturnHandler : IRequestHandler<CreateVehicleReturnCommand, OMSResponse>
{
    private readonly IVehicleReturnService _vehicleReturnService;
    public CreateVehicleReturnHandler(IVehicleReturnService vehicleReturnService)
    {
        _vehicleReturnService = vehicleReturnService;
    }

    public async Task<OMSResponse> Handle(CreateVehicleReturnCommand request, CancellationToken cancellationToken)
    {
        var createVehicleReturnResponse = await _vehicleReturnService.CreateVehicleReturn(request.vehicleReturnDto.Adapt<VehicleReturn>());
        if (createVehicleReturnResponse.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.CreatedResponse(createVehicleReturnResponse);
    }
}