namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class RemoveUserFromCaseCommandHandler : IRequestHandler<RemoveUserFromCaseCommand, OMSResponse>
{
    private readonly ICRMCaseService _crmCaseService;

    public RemoveUserFromCaseCommandHandler(ICRMCaseService crmCaseService)
    {
        _crmCaseService = crmCaseService;
    }

    public async Task<OMSResponse> Handle(RemoveUserFromCaseCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var caseRemoveInput = command.RemoveUserFromCaseInputModel;
        var existingCase = context.Items["crmCase"];
        

        if (existingCase.IsNotNull())
        {
            var castedCase = (CRMCase)existingCase;

            var existingAssgn = await _crmCaseService.GetCaseAssignedToUserAsync(caseRemoveInput.CaseId);
         
            if (existingAssgn.IsNotNull())
            {
                var newCRMCaseAssignedToUser = new CRMCaseAssignedToUser()
                {
                    CRMCaseId = caseRemoveInput.CaseId,
                    PersonId = caseRemoveInput.AssignedToUserId
                };

                operation = await _crmCaseService.RemoveAssignedUserFromCaseAsync(newCRMCaseAssignedToUser, castedCase);
                operation.Message = "User Successfully Removed From Case";

                return OMSResponse.UpdateResponse(operation);
            }
        } 
        return OMSResponse.UpdateResponse(operation);
    }
}

