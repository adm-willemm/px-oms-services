namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmAddOns;

public record GetAllCrmCaseCategoriesQuery : IRequest<OMSResponse>
{
    public int? RequestTypeId { get; set; }

    public GetAllCrmCaseCategoriesQuery(int? requestTypeId)
    {
        RequestTypeId = requestTypeId;
    }
}
