namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class CancelCaseCommandHandler : IRequestHandler<CancelCaseCommand, OMSResponse>
{
    private readonly ICRMCaseService _crmCaseService;

    public CancelCaseCommandHandler(ICRMCaseService crmCaseService)
    {
        _crmCaseService = crmCaseService;
    }

    public async Task<OMSResponse> Handle(CancelCaseCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var caseCancelInput = command.CancelCaseInputModel;
        var existingCase = context.Items["crmCase"];

        if (existingCase.IsNotNull())
        {
            var castedCase = (CRMCase)existingCase;

            if (castedCase.CRMCaseStatusId == (int)CrmCaseStatusEnum.Cancelled || castedCase.CRMCaseStatusId == (int)CrmCaseStatusEnum.Closed ||
                castedCase.CRMCaseStatusId == (int)CrmCaseStatusEnum.Resolved)
                return OMSResponse.CustomResponse(false, castedCase, "This case cannot be cancelled");

            var statusChange = new CRMCaseStatusChange
            {
                IsActive = true,
                CRMCaseId = caseCancelInput.CaseId,
                CRMCaseStatusId = (int)CrmCaseStatusEnum.Cancelled,
                Comment = caseCancelInput.Comment,
                Created = caseCancelInput.ActionDate,
                CreatedBy = caseCancelInput.ActionBy,
                IsDeleted = false
            };
        
            _ = await _crmCaseService.AddCaseStatusChangeAsync(statusChange);

            castedCase.CRMCaseStatusId = (int)CrmCaseStatusEnum.Cancelled;
            castedCase.CRMCaseResolutionTypeId = caseCancelInput.ResolutionTypeId;
            castedCase.CRMCaseResolutionTypeOther = (caseCancelInput.ResolutionTypeOther != null)? caseCancelInput.ResolutionTypeOther : string.Empty;
            castedCase.Modified = caseCancelInput.ActionDate;
            castedCase.ModifiedBy = caseCancelInput.ActionBy;
            operation = await _crmCaseService.UpdateCaseAsync(castedCase);

            operation.Message = "Case Successfully Cancelled";
        }
        return OMSResponse.UpdateResponse(operation);
    }
}

