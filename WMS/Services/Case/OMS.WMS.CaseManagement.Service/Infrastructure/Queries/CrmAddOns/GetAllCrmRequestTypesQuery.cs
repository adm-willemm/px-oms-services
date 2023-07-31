namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmAddOns;

public record GetAllCrmRequestTypesQuery : IRequest<OMSResponse>
{
    public int? ServiceTypeId { get; set; }

    public GetAllCrmRequestTypesQuery(int? serviceTypeId)
    {
        ServiceTypeId = serviceTypeId;
    }
}
