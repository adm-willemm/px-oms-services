namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.UomQueries;

public record GetUomsByCategoryIdQuery : IRequest<OMSResponse>
{
    public int UomCategoryId { get; set; }

    public GetUomsByCategoryIdQuery(int uomCategoryId)
    {
        UomCategoryId = uomCategoryId; 
    }
}
