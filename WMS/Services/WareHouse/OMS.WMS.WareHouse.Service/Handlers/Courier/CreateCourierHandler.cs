using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Requests.Couriers;
using OMS.WMS.WareHouse.Service.Commands.Courier;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.Courier;

public class CreateCourierHandler : IRequestHandler<CreateCourierCommand, OMSResponse>
{
    private readonly ICourierService _courierService;
    public CreateCourierHandler(ICourierService courierService)
    {
        _courierService = courierService;
    }
    public async Task<OMSResponse> Handle(CreateCourierCommand request, CancellationToken cancellationToken)
    {
        var courierRequest = request.CreateCourierRequest;
        var result = await _courierService.GetCourierByCompanyId(request.CompanyId);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(result.ReformedJson().Adapt<CourierDto>(), CustomResponseMessages.AlreadyExists("Courier"));

        result = await _courierService.CreateCourier(courierRequest.ToCourierDb(request.CompanyId));
        if (result.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(result.ReformedJson().Adapt<CourierDto>());
    }
}
