namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class DeleteCaseCommandHandler : IRequestHandler<DeleteCaseCommand, OMSResponse>
{
    private readonly ICRMCaseService _crmCaseService;

    public DeleteCaseCommandHandler(ICRMCaseService crmCaseService)
    {
        _crmCaseService = crmCaseService;
    }

    public async Task<OMSResponse> Handle(DeleteCaseCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var existingCase = context.Items["crmCase"];

        if (existingCase.IsNotNull())
        {
            var crmCase = (CRMCase)existingCase;
            crmCase.IsDeleted = true;
            operation = await _crmCaseService.DeleteCaseAsync(crmCase);
        }
        return OMSResponse.DeleteResponse(operation);
    }
}

