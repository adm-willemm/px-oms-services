namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class GetCaseNotesByCaseIdCommandHandler : IRequestHandler<GetCaseNotesByCaseIdQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCaseNotesByCaseIdCommandHandler( 
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    } 

    public async Task<OMSResponse> Handle(GetCaseNotesByCaseIdQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(
            await _getQuery.GetAllAsync<CrmCaseNoteOutputModel>(
            CaseQueryConstants.GetCaseNotesByCaseId, query)); 
    }
}

