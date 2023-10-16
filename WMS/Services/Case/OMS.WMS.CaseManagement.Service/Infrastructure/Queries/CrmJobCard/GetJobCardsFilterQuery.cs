namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

public record GetJobCardsFilterQuery : IRequest<OMSResponse>
{
    public GetJobCardByFiltersInputModel JobCardFilterRequest { get; }

    public GetJobCardsFilterQuery(GetJobCardByFiltersInputModel model)
    {
        JobCardFilterRequest = model;
    }
}
