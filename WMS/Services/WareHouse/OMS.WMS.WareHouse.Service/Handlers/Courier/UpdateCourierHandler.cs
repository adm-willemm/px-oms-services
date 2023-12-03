using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.WareHouse.Service.Commands.Couriers;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.Courier;
using BuildingBlocks.Domain.Entities;

public class UpdateCourierHandler : IRequestHandler<UpdateCourierCommand, OMSResponse>
{
    private readonly ICourierService _courierService;
    public UpdateCourierHandler(ICourierService courierService)
    {
        _courierService = courierService;
    }

    public async Task<OMSResponse> Handle(UpdateCourierCommand request, CancellationToken cancellationToken)
    {
        var result = await _courierService.GetCourierByCompanyId(request.CourierDto.CompanyId);
        if (result.IsNotNull())
            return OMSResponse.CustomObjectExistsResponse(result.Adapt<CourierDto>());

        var response = await _courierService.UpdateCourier(request.CourierDto.Adapt<Courier>());
        if (response.IsNull())
            return OMSResponse.CustomResponse(false, CustomResponseMessages.NotUpdated("Company"));
        return OMSResponse.SuccessResponse(result.Adapt<CourierDto>());
    }
}