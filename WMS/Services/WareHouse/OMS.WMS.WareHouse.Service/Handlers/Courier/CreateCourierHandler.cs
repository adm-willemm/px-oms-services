using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.WareHouse.Service.Commands.Courier;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.Courier;
using BuildingBlocks.Domain.Entities;

public class CreateCourierHandler : IRequestHandler<CreateCourierCommand, OMSResponse>
{
    private readonly ICourierService _courierService;
    public CreateCourierHandler(ICourierService courierService)
    {
        _courierService = courierService;
    }
    public async Task<OMSResponse> Handle(CreateCourierCommand request, CancellationToken cancellationToken)
    {
        var result = await _courierService.GetCourierByCompanyId(request.CourierDto.CompanyId);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(result.Adapt<CourierDto>(), CustomResponseMessages.AlreadyExists("Company"));

        result = await _courierService.CreateCourier(request.CourierDto.Adapt<Courier>());
        if (result.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.CreatedResponse(result.Adapt<CourierDto>());
    }
}