namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.UomQueries;

public record GetUomByIdQuery : IRequest<OMSResponse>
{
    public int UomId { get; set; }

    public GetUomByIdQuery(int uomId)
    {
        UomId = uomId;
    }
}
