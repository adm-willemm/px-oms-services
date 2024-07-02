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

            if (existingAssgn.IsNotNull() && existingAssgn.CRMCaseId == caseAssgnInput.CaseId && existingAssgn.PersonId == caseAssgnInput.AssignToUserId)
            {
                return OMSResponse.UpdateResponse(new SpResponse() { Code = 200, Message = "Team is already assigned to this case", Success = false });
            }
            else if (existingAssgn != null && existingAssgn.CRMCaseId == caseAssgnInput.CaseId)
            {
                existingAssgn.PersonId = caseAssgnInput.AssignToUserId;
                castedCase.CRMCaseStatusId = 12;
            }


            castedCase.CRMCaseAssignedToUser = new CRMCaseAssignedToUser
            {
                CRMCaseId = caseAssgnInput.CaseId,
                PersonId = caseAssgnInput.AssignToUserId,
                Created = DateTimeOffset.Now

            };

            var statusChange = new CRMCaseStatusChange
            {
                IsActive = true,
                CRMCaseId = caseAssgnInput.CaseId,
                CRMCaseStatusId = castedCase.CRMCaseStatusId != null ? castedCase.CRMCaseStatusId.Value : 1,
                Comment = caseAssgnInput.Comment,
                Created = DateTimeOffset.Now,
                CreatedBy = caseAssgnInput.CreatedBy,
                IsDeleted = false
            };

            if (existingAssgn.IsNotNull())
            {
                if (castedCase.CRMCaseStatusId == (int)CrmCaseStatusEnum.ReAssign)
                {
                    castedCase.CRMCaseStatusChanges.Add(statusChange);                    
                    operation = await _crmCaseService.UpdateCaseAssignedToUserAsync(caseAssgnInput.Adapt(existingAssgn), castedCase);
                    operation.Message = "Case Successfully Reassigned to User";
                    return OMSResponse.UpdateResponse(operation);
                }
                else
                {
                    castedCase.CRMCaseStatusId = (int)CrmCaseStatusEnum.ReAssign;
                    castedCase.CRMCaseStatusChanges.Add(statusChange);
                    castedCase.CurrentStatusId = castedCase.CRMCaseStatusId != null ? castedCase.CRMCaseStatusId.Value : 1;
                    await _crmCaseService.UpdateCaseAsync(castedCase);
                    return OMSResponse.UpdateResponse(new SpResponse() { Code = 200, Data = castedCase, Message = "Case Successfully Reassigned to User", Success = true });
                }
            }
            else
            {
                var newCRMCaseAssignedToUser = new CRMCaseAssignedToUser()
                {
                   CRMCaseId = caseAssgnInput.CaseId, PersonId = caseAssgnInput.AssignToUserId, Created = DateTimeOffset.Now
                };

                operation = await _crmCaseService.AddCaseAssignedToUserAsync(newCRMCaseAssignedToUser, castedCase);

                castedCase.CRMCaseStatusId = (int)CrmCaseStatusEnum.Assigned;
                castedCase.CRMCaseStatusChanges.Add(statusChange);
                castedCase.CurrentStatusId = castedCase.CRMCaseStatusId != null ? castedCase.CRMCaseStatusId.Value : 1;
                await _crmCaseService.UpdateCaseAsync(castedCase);
                operation.Message = "Case Successfully Assigned to User";
                return OMSResponse.UpdateResponse(operation);
            }
        } 
        return OMSResponse.UpdateResponse(operation);
    }
}

