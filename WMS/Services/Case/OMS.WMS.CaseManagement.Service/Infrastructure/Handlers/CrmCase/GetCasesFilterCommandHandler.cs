namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class GetCasesFilterCommandHandler : IRequestHandler<GetCasesFilterQuery, OMSResponse>
{
    private readonly ICrmCaseService _crmCaseService;

    public GetCasesFilterCommandHandler(ICrmCaseService crmCaseService)
    {
        _crmCaseService = crmCaseService;
    }

    public async Task<OMSResponse> Handle(GetCasesFilterQuery command, CancellationToken cancellationToken)
    {
        var data = await _crmCaseService.GetCasesByFilterAsync(command.CaseFilterRequest);
        var mappedData = data.Adapt<IEnumerable<CrmCaseOutputModel>>();
        return OMSResponse.CustomExistsResponse(mappedData);
    }
}

