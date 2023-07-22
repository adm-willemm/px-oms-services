namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmTeam;

public class GetAllCrmUsersByCompanyIdQuery : IRequest<OMSResponse>
{
    public Guid CompanyId { get; set; }
    public GetAllCrmUsersByCompanyIdQuery(Guid companyId)
    {
        CompanyId = companyId;
    }
}
