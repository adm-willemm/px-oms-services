namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class CloseCaseCommandHandler : IRequestHandler<CloseCaseCommand, OMSResponse>
{
    private readonly ICRMCaseService _crmCaseService;

    public CloseCaseCommandHandler(ICRMCaseService crmCaseService)
    {
        _crmCaseService = crmCaseService;
    }

    public async Task<OMSResponse> Handle(CloseCaseCommand command, CancellationToken CloselationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var caseCloseInput = command.CloseCaseInputModel;
        var existingCase = context.Items["crmCase"];

        if (existingCase.IsNotNull())
        {
            var castedCase = (CRMCase)existingCase;

            var created = castedCase.Created;
            var createdBy = castedCase.CreatedBy;

            if (castedCase.CRMCaseStatusId == (int)CrmCaseStatusEnum.Cancelled || castedCase.CRMCaseStatusId == (int)CrmCaseStatusEnum.Closed ||
                castedCase.CRMCaseStatusId == (int)CrmCaseStatusEnum.Resolved)
                return OMSResponse.CustomResponse(false, castedCase, "This case cannot be Closed");

            var statusChange = new CRMCaseStatusChange
            {
                IsActive = true,
                CRMCaseId = caseCloseInput.CaseId,
                CRMCaseStatusId = (int)CrmCaseStatusEnum.Closed,
                Comment = caseCloseInput.Comment,
                Created = DateTimeOffset.Now,
                CreatedBy = caseCloseInput.ModifiedBy,
                IsDeleted = false
            };
        
            _ = await _crmCaseService.AddCaseStatusChangeAsync(statusChange);

            castedCase.CRMCaseStatusId = (int)CrmCaseStatusEnum.Closed;
            castedCase.CRMCaseResolutionTypeId = caseCloseInput.ResolutionTypeId;
            castedCase.CRMCaseResolutionTypeOther = (caseCloseInput.ResolutionTypeOther != null)? caseCloseInput.ResolutionTypeOther : string.Empty;
            castedCase.Created = created;
            castedCase.CreatedBy = createdBy;
            castedCase.Modified = DateTimeOffset.Now;
            castedCase.ModifiedBy = caseCloseInput.ModifiedBy;
            if(await _crmCaseService.UpdateCaseAsync(castedCase))
                operation.Message = "Case Successfully Closed";

           return OMSResponse.CustomResponse(true, castedCase, operation.Message);
        }
        return OMSResponse.UpdateResponse(operation);
    }
}

