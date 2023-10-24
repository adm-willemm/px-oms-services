using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.WareHouse.Service.Commands.CourierDrivers;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.CourierDrivers;

public class CreateCourierDriverHandler : IRequestHandler<CreateCourierDriverCommand, OMSResponse>
{
    private readonly ICourierDriverService _courierDriverService;
    public CreateCourierDriverHandler(ICourierDriverService courierDriverService)
    {
        _courierDriverService = courierDriverService;
    }

    public async Task<OMSResponse> Handle(CreateCourierDriverCommand request, CancellationToken cancellationToken)
    {
        var result = await _courierDriverService.GetCourierDriverByPersonId(request.CourierDriverDto.PersonId);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(result.Adapt<CourierDriverDto>(), CustomResponseMessages.AlreadyExists("Courier Driver"));

        result = await _courierDriverService.GetCourierDriver(request.CourierDriverDto.CourierId, request.CourierDriverDto.PersonId);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(result.Adapt<CourierDriverDto>(), CustomResponseMessages.AlreadyExists("Courier Driver"));
            
        var response = await _courierDriverService.CreateCourierDriver(request.CourierDriverDto.Adapt<CourierDriver>());
        if (response.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.CreatedResponse(response.Adapt<CourierDriverDto>());
    }
}