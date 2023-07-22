namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;

public class GetCasesFilterQuery : IRequest<CrmOutputPaginatedData>
{
    public GetCaseByFiltersInputModel CaseFilterRequest { get; }

    public GetCasesFilterQuery(GetCaseByFiltersInputModel model)
    {
        CaseFilterRequest = model;
    }
}
