namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmCaseSolutionTypeCommandHandler : IRequestHandler<GetCrmCaseSolutionTypeQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCrmCaseSolutionTypeCommandHandler(  
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetCrmCaseSolutionTypeQuery query, CancellationToken cancellationToken)
    { 
        return OMSResponse.CustomExistsResponse((await _getQuery.GetAllAsync
            <CrmCaseSolutionTypeOutputModel>(CaseQueryConstants.GetAllCrmCaseSolutionType)));
    }
}

