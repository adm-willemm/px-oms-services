using Mapster;
using OMS.WMS.CaseManagement.Service.Models.Output;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class GetCaseByIdCommandHandler : IRequestHandler<GetCaseByIdQuery, OMSResponse>
{
    private readonly ICrmCaseService _crmCaseService;

    public GetCaseByIdCommandHandler(ICrmCaseService crmCaseService)
    {
        _crmCaseService = crmCaseService;
    }

    public async Task<OMSResponse> Handle(GetCaseByIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _crmCaseService.GetCaseByIdAsync(query.CaseId);
        var mappedData = data?.Adapt<CrmCaseOutputModel>();
        return OMSResponse.CustomExistsResponse(mappedData);
    }
}

