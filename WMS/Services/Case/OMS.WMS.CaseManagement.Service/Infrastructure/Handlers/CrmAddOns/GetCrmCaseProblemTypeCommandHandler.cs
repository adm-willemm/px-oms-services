namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmCaseProblemTypeCommandHandler : IRequestHandler<GetCrmCaseProblemTypeQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCrmCaseProblemTypeCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetCrmCaseProblemTypeQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _getQuery.GetAllAsync
            <CrmCaseProblemTypeOutputModel?>(CaseQueryConstants.GetAllCrmCaseProblemType)));
    }
}


