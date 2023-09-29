namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class UpdateCaseCommandHandler : IRequestHandler<UpdateCaseCommand, OMSResponse>
{
    private readonly ICrmCaseService _crmCaseService;

    public UpdateCaseCommandHandler(ICrmCaseService crmCaseService)
    {
        _crmCaseService = crmCaseService;
    }

    public async Task<OMSResponse> Handle(UpdateCaseCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var existingCase = context.Items["crmCase"];

        if (existingCase.IsNotNull())
        {
            var mappedCase = command.UpdateCaseInputModel.Adapt((CRMCase)existingCase); 

            operation = await _crmCaseService.UpdateCaseAsync(mappedCase);
        }
        return OMSResponse.UpdateResponse(operation);
    }
}

