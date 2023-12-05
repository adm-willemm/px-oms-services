namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

public record GetJobCardByIdQuery : IRequest<OMSResponse>
{
    public Guid JobCardId { get; }

    public GetJobCardByIdQuery(Guid jobCardId)
    {
        JobCardId = jobCardId;
    }
}
