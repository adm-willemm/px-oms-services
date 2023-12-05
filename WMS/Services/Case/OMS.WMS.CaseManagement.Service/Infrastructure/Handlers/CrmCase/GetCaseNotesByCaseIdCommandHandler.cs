namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class GetCaseNotesByCaseIdCommandHandler : IRequestHandler<GetCaseNotesByCaseIdQuery, OMSResponse>
{
    private readonly ICrmCaseNoteService _crmCaseNoteService;

    public GetCaseNotesByCaseIdCommandHandler(
                        ICrmCaseNoteService crmCaseNoteService)
    {
        _crmCaseNoteService = crmCaseNoteService;
    }

    public async Task<OMSResponse> Handle(GetCaseNotesByCaseIdQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(
            (await _crmCaseNoteService.GetCaseNotesByCaseIdAsync(query.CaseId)).Adapt<IEnumerable<CrmCaseNoteOutputModel>>());
    }
}

