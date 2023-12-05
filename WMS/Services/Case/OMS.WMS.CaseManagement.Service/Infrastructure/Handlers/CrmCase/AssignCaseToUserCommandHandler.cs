namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class AssignCaseToUserCommandHandler : IRequestHandler<AssignCaseToUserCommand, OMSResponse>
{
    private readonly ICRMCaseService _crmCaseService;

    public AssignCaseToUserCommandHandler(ICRMCaseService crmCaseService)
    {
        _crmCaseService = crmCaseService;
    }

    public async Task<OMSResponse> Handle(AssignCaseToUserCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var caseAssgnInput = command.AssignCaseToUserInputModel;
        var existingCase = context.Items["crmCase"];

        if (existingCase.IsNotNull())
        {
            var castedCase = (CRMCase)existingCase;

            var existingAssgn = await _crmCaseService.GetCaseAssignedToUserAsync(caseAssgnInput.CaseId);

            castedCase.CRMCaseAssignedToUser = new CRMCaseAssignedToUser
            {
                CRMCaseId = caseAssgnInput.CaseId,
                PersonId = caseAssgnInput.AssignToUserId
            };

            var statusChange = new CRMCaseStatusChange
            {
                IsActive = true,
                CRMCaseId = caseAssgnInput.CaseId,
                CRMCaseStatusId = castedCase.CRMCaseStatusId,
                Comment = caseAssgnInput.Comment,
                Created = caseAssgnInput.ActionDate,
                CreatedBy = caseAssgnInput.ActionBy,
                IsDeleted = false
            };

            if (existingAssgn.IsNotNull())
            {
                if (castedCase.CRMCaseStatusId == (int)CrmCaseStatusEnum.ReAssign)
                {
                    _ = await _crmCaseService.AddCaseStatusChangeAsync(statusChange);
                    operation = await _crmCaseService.UpdateCaseAssignedToUserAsync(caseAssgnInput.Adapt(existingAssgn), castedCase);
                }
                else
                {
                    castedCase.CRMCaseStatusId = (int)CrmCaseStatusEnum.ReAssign;
                    _ = await _crmCaseService.AddCaseStatusChangeAsync(statusChange);
                    castedCase.CurrentStatusId = castedCase.CRMCaseStatusId;
                    operation = await _crmCaseService.UpdateCaseAsync(castedCase);
                }
            }
            else
            {
                castedCase.CRMCaseStatusId = (int)CrmCaseStatusEnum.Assigned;
                    _ = await _crmCaseService.AddCaseStatusChangeAsync(statusChange);
                castedCase.CurrentStatusId = castedCase.CRMCaseStatusId;
                operation = await _crmCaseService.UpdateCaseAsync(castedCase);
            }
            operation.Message = "Case Successfully Assigned to User";
        } 
        return OMSResponse.UpdateResponse(operation);
    }
}

