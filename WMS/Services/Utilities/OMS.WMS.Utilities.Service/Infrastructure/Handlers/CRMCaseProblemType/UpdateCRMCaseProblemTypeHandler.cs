using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateCRMCaseProblemTypeHandler : IRequestHandler<UpdateCRMCaseProblemTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateCRMCaseProblemTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateCRMCaseProblemTypeCommand command, CancellationToken cancellationToken)
    {
        var CRMCaseProblemType = await _utilityService.GetCRMCaseProblemTypeById(command.model.Id);
        if (CRMCaseProblemType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find CRM Case Problem Type record to update!");

        command.model.Created = CRMCaseProblemType.Created;
        command.model.CreatedBy = CRMCaseProblemType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateCRMCaseProblemType(command.model.Adapt<CRMCaseProblemType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}