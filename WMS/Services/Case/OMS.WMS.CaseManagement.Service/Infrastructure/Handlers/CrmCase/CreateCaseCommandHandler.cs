namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class CreateCaseCommandHandler : IRequestHandler<CreateCaseCommand, OMSResponse>
{
    private readonly ICrmCaseService _crmCaseService;

    public CreateCaseCommandHandler(ICrmCaseService crmCaseService)
    {
        _crmCaseService = crmCaseService; 
    }

    public async Task<OMSResponse> Handle(CreateCaseCommand command, CancellationToken cancellationToken)
    {
        var operation = await _crmCaseService.CreateCaseAsync(command.CreateCaseInputModel.Adapt<CRMCase>());
        return OMSResponse.CreateResponse(operation);
    }
}

