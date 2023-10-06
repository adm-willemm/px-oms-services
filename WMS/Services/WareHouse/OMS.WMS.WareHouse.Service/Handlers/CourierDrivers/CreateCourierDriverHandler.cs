using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Requests.CourierDrivers;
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
        var courierDriverRequest = request.CreateCourierDriverRequest;
        var result = await _courierDriverService.GetCourierDriver(courierDriverRequest.CourierId, courierDriverRequest.PersonId);
        if (result.IsNotNull())
            return OMSResponse.CustomObjectExistsResponse(result.Adapt<CourierDriverDto>());

        result = await _courierDriverService.GetCourierDriverByPersonId(courierDriverRequest.PersonId);
        if (result.IsNotNull())
            return OMSResponse.CustomObjectExistsResponse(result.Adapt<CourierDriverDto>());

        var response = await _courierDriverService.CreateCourierDriver(courierDriverRequest.ToCourierDriverDb());
        if (response.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(response.Adapt<CourierDriverDto>());
    }
}
