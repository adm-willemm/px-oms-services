using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;

public class GetCasesFilterCommand : IRequest<CrmOutputPaginatedData>
{
    public GetCaseByFiltersInputModel CaseFilterRequest { get; }

    public GetCasesFilterCommand(GetCaseByFiltersInputModel model)
    {
        CaseFilterRequest = model;
    }
}
