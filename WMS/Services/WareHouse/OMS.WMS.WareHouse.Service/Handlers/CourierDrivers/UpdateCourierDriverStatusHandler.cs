using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Requests.CourierDrivers;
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
        var courierDriverRequest = request.UpdateCourierDriverStatusRequest;
        var result = await _courierDriverService.GetCourierDriver(courierDriverRequest.CourierId, courierDriverRequest.PersonId);
        if (result.IsNull())
            return OMSResponse.CustomObjectExistsResponse(result);

        result.IsActive = courierDriverRequest.IsActive;
        if (!await _courierDriverService.UpdateCourierDriver(result))
            return OMSResponse.CustomResponse(false, message: CourierDriverCustomMessages.CourierDrivertatusNotUpdated);

        return OMSResponse.SuccessResponse(result.Adapt<CourierDriverDto>());
    }
}
