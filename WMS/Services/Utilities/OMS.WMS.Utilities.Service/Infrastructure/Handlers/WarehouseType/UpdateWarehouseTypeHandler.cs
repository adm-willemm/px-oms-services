using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateWarehouseTypeHandler : IRequestHandler<UpdateWarehouseTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateWarehouseTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateWarehouseTypeCommand command, CancellationToken cancellationToken)
    {
        var WarehouseType = await _utilityService.GetWarehouseTypeById(command.model.Id);
        if (WarehouseType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Warehouse Type record to update!");

        command.model.Created = WarehouseType.Created;
        command.model.CreatedBy = WarehouseType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateWarehouseType(command.model.Adapt<WarehouseType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}