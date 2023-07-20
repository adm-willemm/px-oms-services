namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class GetAllCrmUsersByCompanyIdCommand : IRequest<OMSResponse>
{
    public Guid CompanyId { get; set; }
    public GetAllCrmUsersByCompanyIdCommand(Guid companyId)
    {
        CompanyId = companyId; 
    }
}
