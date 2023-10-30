namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

public record GetJobCardsExportFilterQuery : IRequest<ReportResponse>
{
    public JobCardCsvExportInputModel JobCardFilterRequest { get; }

    public GetJobCardsExportFilterQuery(JobCardCsvExportInputModel model) 
    {
        JobCardFilterRequest = model;
    }
}
