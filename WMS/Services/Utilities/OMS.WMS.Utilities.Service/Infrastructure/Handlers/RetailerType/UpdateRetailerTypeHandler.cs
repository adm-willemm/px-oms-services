using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateRetailerTypeHandler : IRequestHandler<UpdateRetailerTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateRetailerTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateRetailerTypeCommand command, CancellationToken cancellationToken)
    {
        var RetailerType = await _utilityService.GetRetailerTypeById(command.model.Id);
        if (RetailerType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Retailer Type record to update!");

        command.model.Created = RetailerType.Created;
        command.model.CreatedBy = RetailerType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateRetailerType(command.model.Adapt<RetailerType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}