namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmCaseSourceCommandHandler : IRequestHandler<GetCrmCaseSourceQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCrmCaseSourceCommandHandler( 
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetCrmCaseSourceQuery query, CancellationToken cancellationToken)
    { 
        return OMSResponse.CustomExistsResponse((await _getQuery.GetAllAsync
            <CrmCaseSourceOutputModel>(CaseQueryConstants.GetAllCrmCaseSource)));
    }
}

