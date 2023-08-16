namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmCaseTypeCommandHandler : IRequestHandler<GetCrmCaseTypeQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCrmCaseTypeCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetCrmCaseTypeQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _getQuery.GetAllAsync
            <CrmCaseTypeOutputModel>(CaseQueryConstants.GetAllCrmCaseType)));
    }
}

