namespace OMS.WMS.CaseManagement.Service.Service;

public sealed class CaseManagementService : ICaseManagementService
{
    private readonly IMediator _mediator;

    public CaseManagementService(IMediator mediator)
    {
        _mediator = mediator;
    }

    #region Case
    public async Task<OMSResponse> CreateCaseDetailsAsync(CreateCaseDetailsInputModel model)
    {
        return await _mediator.Send(new CreateCaseDetailsCommand(model));
    }

    public async Task<OMSResponse> UpdateCaseDetailsAsync(UpdateCaseDetailsInputModel model)
    {
        return await _mediator.Send(new UpdateCaseDetailsCommand(model));
    }
    public async Task<OMSResponse> DeleteCaseAsync(DeleteCaseInputModel model)
    {
        return await _mediator.Send(new DeleteCaseCommand(model));
    }
    public async Task<OMSResponse> GetCasesByFilterAsync(GetCaseByFiltersInputModel model)
    {
        return await _mediator.Send(new GetCasesFilterQuery(model));
    }
    public async Task<OMSResponse> GetCaseByIdAsync(string caseId)
    {
        return await _mediator.Send(new GetCaseByIdQuery(caseId));
    }

    public async Task<OMSResponse> GetCaseOverviewByIdAsync(Guid caseId)
    {
        return await _mediator.Send(new GetCaseOverviewByIdQuery(caseId));
    }
    #endregion

    #region Case Note
    public async Task<OMSResponse> AddCaseNoteAsync(AddCaseNoteInputModel model)
    {
        return await _mediator.Send(new AddCaseNoteCommand(model));
    }
    public async Task<OMSResponse> UpdateCaseNoteAsync(UpdateCaseNoteInputModel model)
    {
        return await _mediator.Send(new UpdateCaseNoteCommand(model));
    } 
    public async Task<OMSResponse> DeleteCaseNoteAsync(DeleteCaseNoteInputModel model)  
    {
        return await _mediator.Send(new DeleteCaseNoteCommand(model));
    }
    public async Task<OMSResponse> GetCaseNoteByIdAsync(Guid Id)
    {
        return await _mediator.Send(new GetCaseNoteByIdQuery(Id));
    }
    public async Task<OMSResponse> GetCaseNotesByCaseIdAsync(Guid caseId)
    {
        return await _mediator.Send(new GetCaseNotesByCaseIdQuery(caseId)); 
    }
    #endregion

    public async Task<OMSResponse> AssignCaseAsync(AssignCaseInputModel model)
    {
        return await _mediator.Send(new AssignCaseCommand(model)); 
    }
}