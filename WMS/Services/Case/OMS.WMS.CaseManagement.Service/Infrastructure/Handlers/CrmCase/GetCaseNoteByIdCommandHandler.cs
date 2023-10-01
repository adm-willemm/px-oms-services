namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class GetCaseNoteByIdCommandHandler : IRequestHandler<GetCaseNoteByIdQuery, OMSResponse>
{
    private readonly ICrmCaseNoteService _crmCaseNoteService;

    public GetCaseNoteByIdCommandHandler(
                        ICrmCaseNoteService crmCaseNoteService)
    {
        _crmCaseNoteService = crmCaseNoteService;
    }

    public async Task<OMSResponse> Handle(GetCaseNoteByIdQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(
            (await _crmCaseNoteService.GetCaseNoteByIdAsync(query.NoteId))?.Adapt<CrmCaseNoteOutputModel>());
    }
}

