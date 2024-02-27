namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class UpdateCaseHandler : IRequestHandler< UpdateCaseCommand, OMSResponse>
{
    private readonly ICRMCaseService _crmCaseService;        

    public UpdateCaseHandler(ICRMCaseService caseService)
    {
        _crmCaseService = caseService;
    }

    public async Task<OMSResponse> Handle(UpdateCaseCommand command, CancellationToken cancellationToken)
    {
        var crmCase = await _crmCaseService.GetCaseByIdAsync(command.model.Id);
        if (crmCase == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find a Case record to update!");

        //var validationResult = new CreateCompanyRequestValidator().Validate(command.model);
        //if (!validationResult.IsValid)
        //    return OMSResponse.BadRequestResponse(validationResult.Errors);

        command.model.Created = crmCase.Created;
        command.model.CreatedBy = crmCase.CreatedBy;
        command.model.Modified = DateTimeOffset.Now;

        if (await _crmCaseService.UpdateCaseAsync(command.model.Adapt<BuildingBlocks.Domain.Entities.CRMCase>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}

