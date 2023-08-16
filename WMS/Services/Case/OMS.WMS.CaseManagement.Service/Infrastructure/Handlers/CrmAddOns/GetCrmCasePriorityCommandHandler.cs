namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmCasePriorityCommandHandler : IRequestHandler<GetCrmCasePriorityQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCrmCasePriorityCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetCrmCasePriorityQuery command, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _getQuery.GetAllAsync
            <CrmCasePriorityOutputModel?>(CaseQueryConstants.GetAllCrmCasePriority)));
    }
}


