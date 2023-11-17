namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class CreateCaseCommandHandler : IRequestHandler<CreateCaseCommand, OMSResponse>
{
    private readonly ICRMCaseService _crmCaseService;

    public CreateCaseCommandHandler(ICRMCaseService crmCaseService)
    {
        _crmCaseService = crmCaseService;
    }

    public async Task<OMSResponse> Handle(CreateCaseCommand command, CancellationToken cancellationToken)
    {
        var operation = await _crmCaseService.CreateCaseAsync(command.CreateCaseInputModel.Adapt<CRMCase>());
        return OMSResponse.CreateResponse(operation);
    }
}

