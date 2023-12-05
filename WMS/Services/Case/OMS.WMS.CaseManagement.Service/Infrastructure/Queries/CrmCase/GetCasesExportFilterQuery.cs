namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;

public record GetCasesExportFilterQuery : IRequest<ReportResponse>
{
    public CaseCsvExportInputModel CaseFilterRequest { get; }

    public GetCasesExportFilterQuery(CaseCsvExportInputModel model) 
    {
        CaseFilterRequest = model;
    }
}
