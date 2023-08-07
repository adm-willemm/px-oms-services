namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmServiceCaseTypesCommandHandler : IRequestHandler<GetAllCrmServiceCaseTypesQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCrmServiceCaseTypesCommandHandler( 
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetAllCrmServiceCaseTypesQuery command, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _getQuery.GetAllAsync
            <CrmServiceCaseTypesOutputModel>(CaseQueryConstants.GetAllCrmServiceCaseTypes)));
    }
}

