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
        var model = command.CreateCaseInputModel.Adapt<CRMCase>();
        model.Id = Guid.NewGuid();
        var operation = await _crmCaseService.CreateCaseAsync(model);
        return OMSResponse.CreateResponse(operation);
    }
}

