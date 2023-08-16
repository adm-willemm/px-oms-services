namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmCaseAreaCommandHandler : IRequestHandler<GetCrmCaseAreaQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCrmCaseAreaCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetCrmCaseAreaQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse( 
            (await _getQuery.GetAllAsync
            <CrmCaseAreaOutputModel?>(CaseQueryConstants.GetAllCrmCaseArea)));
    }
}


