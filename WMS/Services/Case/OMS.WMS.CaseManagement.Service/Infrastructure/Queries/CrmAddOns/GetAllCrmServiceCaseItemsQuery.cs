namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmAddOns;

public record GetAllCrmServiceCaseItemsQuery : IRequest<OMSResponse>  
{
    public int? CaseCategoryId { get; set; }

    public GetAllCrmServiceCaseItemsQuery(int? caseCategoryId)
    {
        CaseCategoryId = caseCategoryId;
    }
}
