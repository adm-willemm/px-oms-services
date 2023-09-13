using BuildingBlocks.Domain.Models.Request;

namespace OMS.WMS.Inventory.Service.Models.Input
{
    public record GetProductsByFiltersInputModel : BasePaginationRequest
    {
        public string? CategoryIds { get; set; }
        public string? ProductTypeIds { get; set; }
        public string? Search { get; set; }
    }
}
