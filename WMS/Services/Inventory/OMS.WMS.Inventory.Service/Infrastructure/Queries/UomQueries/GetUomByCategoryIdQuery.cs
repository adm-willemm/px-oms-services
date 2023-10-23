namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.UomQueries;

public record GetUomByCategoryIdQuery : IRequest<OMSResponse>
{
    public int UomCategoryId { get; set; }

    public GetUomByCategoryIdQuery(int uomCategoryId)
    {
        UomCategoryId = uomCategoryId; 
    }
}
