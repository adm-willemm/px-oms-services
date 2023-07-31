namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmRequestTypesCommandHandler : IRequestHandler<GetAllCrmRequestTypesQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCrmRequestTypesCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetAllCrmRequestTypesQuery command, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _getQuery.GetAllAsync
            <CrmRequestTypesOutputModel?>(CaseQueryConstants.GetAllCrmRequestTypes, new { command.ServiceTypeId })));
    }
}


