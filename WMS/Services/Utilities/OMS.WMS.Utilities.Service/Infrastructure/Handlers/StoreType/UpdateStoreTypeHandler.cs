using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateStoreTypeHandler : IRequestHandler<UpdateStoreTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateStoreTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateStoreTypeCommand command, CancellationToken cancellationToken)
    {
        var StoreType = await _utilityService.GetStoreTypeById(command.model.Id);
        if (StoreType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Store Type record to update!");

        command.model.Created = StoreType.Created;
        command.model.CreatedBy = StoreType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateStoreType(command.model.Adapt<StoreType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}