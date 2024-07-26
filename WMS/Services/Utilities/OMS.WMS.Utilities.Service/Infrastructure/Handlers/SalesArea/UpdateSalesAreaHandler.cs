using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateSalesAreaHandler : IRequestHandler<UpdateSalesAreaCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateSalesAreaHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateSalesAreaCommand command, CancellationToken cancellationToken)
    {
        var SalesArea = await _utilityService.GetSalesAreaById(command.model.Id);
        if (SalesArea == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Sales Area record to update!");

        command.model.Created = SalesArea.Created;
        command.model.CreatedBy = SalesArea.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateSalesArea(command.model.Adapt<SalesArea>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}