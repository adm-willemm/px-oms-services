namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;

public record GetCrmCaseStatusCountByRegionIdQuery : IRequest<OMSResponse>
{
    public Guid RegionId { get; }

    public GetCrmCaseStatusCountByRegionIdQuery(Guid regionId)
    {
        RegionId = regionId;
    }
}
