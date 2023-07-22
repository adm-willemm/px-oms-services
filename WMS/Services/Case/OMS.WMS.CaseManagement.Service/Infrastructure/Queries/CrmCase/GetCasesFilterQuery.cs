namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;

public class GetCasesFilterQuery : IRequest<OMSResponse>
{ 
    public GetCaseByFiltersInputModel CaseFilterRequest { get; }

    public GetCasesFilterQuery(GetCaseByFiltersInputModel model)
    {
        CaseFilterRequest = model;
    }
}
