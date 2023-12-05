using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.UomQueries;

public record GetUomByFiltersQuery : IRequest<OMSResponse>
{
    public UomFiltersInputModel UomFiltersInput { get; }
    public GetUomByFiltersQuery(UomFiltersInputModel model)
    {
        UomFiltersInput = model;
    }
}
