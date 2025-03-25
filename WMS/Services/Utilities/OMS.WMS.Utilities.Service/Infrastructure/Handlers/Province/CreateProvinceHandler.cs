using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateProvinceHandler : IRequestHandler<CreateProvinceCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public CreateProvinceHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(CreateProvinceCommand command, CancellationToken cancellationToken)
    {
        var exist = await _utilityService.GetProvinceByCode(command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Province already exists!");

        var existing = await _utilityService.GetProvinceByDescription(command.model.Description);
        if (existing != null)
            return OMSResponse.CustomResponse(false, existing, "Province already exists!");

        command.model.Created = DateTime.Now;
        command.model.IsActive = true;

        var instance = await _utilityService.CreateProvince(command.model.Adapt<Province>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}