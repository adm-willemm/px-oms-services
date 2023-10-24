using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.WareHouse.Service.Commands.CourierDrivers;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.CourierDrivers;

public class UpdateCourierDriverStatusHandler : IRequestHandler<UpdateCourierDriverStatusCommand, OMSResponse>
{
    private readonly ICourierDriverService _courierDriverService;
    public UpdateCourierDriverStatusHandler(ICourierDriverService courierDriverService)
    {
        _courierDriverService = courierDriverService;
    }
    public async Task<OMSResponse> Handle(UpdateCourierDriverStatusCommand request, CancellationToken cancellationToken)
    {
        var result = await _courierDriverService.GetCourierDriver(request.CourierDriverDto.CourierId, request.CourierDriverDto.PersonId);
        if (result.IsNull())
            return OMSResponse.CustomObjectExistsResponse(result);

        if (!await _courierDriverService.UpdateCourierDriver(request.CourierDriverDto.Adapt<CourierDriver>()))
           return OMSResponse.CustomResponse(false, CustomResponseMessages.NotUpdated("Courier Driver"));

        return OMSResponse.SuccessResponse(request.CourierDriverDto);
    }
}