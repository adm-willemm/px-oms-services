namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmServiceCaseItemsCommandHandler : IRequestHandler<GetAllCrmServiceCaseItemsQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCrmServiceCaseItemsCommandHandler(  
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetAllCrmServiceCaseItemsQuery command, CancellationToken cancellationToken)
    { 
        return OMSResponse.CustomExistsResponse((await _getQuery.GetAllAsync
            <CrmServiceCaseItemsOutputModel>(CaseQueryConstants.GetAllCrmServiceCaseItems, new { command.CaseCategoryId })));
    }
}

