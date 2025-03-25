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

            var created = castedCase.Created;
            var createdBy = castedCase.CreatedBy;

            if (castedCase.CRMCaseStatusId == (int)CrmCaseStatusEnum.Cancelled || castedCase.CRMCaseStatusId == (int)CrmCaseStatusEnum.Closed ||
                castedCase.CRMCaseStatusId == (int)CrmCaseStatusEnum.Resolved)
                return OMSResponse.CustomResponse(false, castedCase, "This case cannot be cancelled");

            var statusChange = new CRMCaseStatusChange
            {
                IsActive = true,
                CRMCaseId = caseCancelInput.CaseId,
                CRMCaseStatusId = (int)CrmCaseStatusEnum.Cancelled,
                Comment = caseCancelInput.Comment,
                Created = DateTimeOffset.Now,
                CreatedBy = caseCancelInput.ModifiedBy,
                IsDeleted = false
            };
        
            _ = await _crmCaseService.AddCaseStatusChangeAsync(statusChange);

            castedCase.CRMCaseStatusId = (int)CrmCaseStatusEnum.Cancelled;
            castedCase.CRMCaseResolutionTypeId = caseCancelInput.ResolutionTypeId;
            castedCase.CRMCaseResolutionTypeOther = (caseCancelInput.ResolutionTypeOther != null)? caseCancelInput.ResolutionTypeOther : string.Empty;
            castedCase.Created = created;
            castedCase.CreatedBy = createdBy;
            castedCase.Modified = DateTimeOffset.Now;
            castedCase.ModifiedBy = caseCancelInput.ModifiedBy;
            if(await _crmCaseService.UpdateCaseAsync(castedCase))
                operation.Message = "Case Successfully Cancelled";

           return OMSResponse.CustomResponse(true, castedCase, operation.Message);
        }
        return OMSResponse.UpdateResponse(operation);
    }
}

