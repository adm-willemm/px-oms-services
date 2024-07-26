using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateITCRiskTypeHandler : IRequestHandler<UpdateITCRiskTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateITCRiskTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateITCRiskTypeCommand command, CancellationToken cancellationToken)
    {
        var ITCRiskType = await _utilityService.GetITCRiskTypeById(command.model.Id);
        if (ITCRiskType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find ITC Risk Type record to update!");

        command.model.Created = ITCRiskType.Created;
        command.model.CreatedBy = ITCRiskType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateITCRiskType(command.model.Adapt<ITCRiskType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}