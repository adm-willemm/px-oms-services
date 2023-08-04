namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class GetCaseNoteByIdCommandHandler : IRequestHandler<GetCaseNoteByIdQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCaseNoteByIdCommandHandler( 
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    } 

    public async Task<OMSResponse> Handle(GetCaseNoteByIdQuery query, CancellationToken cancellationToken) 
    {
        return OMSResponse.CustomExistsResponse(
            await _getQuery.GetAsync<CrmCaseNoteOutputModel>(
            CaseQueryConstants.GetCaseNoteById, new { query.NoteId })); 
    }
}

