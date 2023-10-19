namespace OMS.WMS.JobCardManagement.Service.Infrastructure.Queries.CrmJobCard;

public record GetJobCardsExportFilterQuery : IRequest<ReportResponse>
{
    public JobCardCsvExportInputModel JobCardFilterRequest { get; }

    public GetJobCardsExportFilterQuery(JobCardCsvExportInputModel model) 
    {
        JobCardFilterRequest = model;
    }
}
