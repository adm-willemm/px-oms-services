namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class DeleteCaseCommandHandler : IRequestHandler<DeleteCaseCommand, OMSResponse>
{
    private readonly ICrmCaseService _crmCaseService;

    public DeleteCaseCommandHandler(ICrmCaseService crmCaseService)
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
            crmCase.IsActive = false;
            operation = await _crmCaseService.DeleteCaseAsync(crmCase);
        }
        return OMSResponse.DeleteResponse(operation);
    }
}

