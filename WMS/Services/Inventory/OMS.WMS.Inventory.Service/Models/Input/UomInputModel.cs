using BuildingBlocks.Domain.Models.Request;

namespace OMS.WMS.Inventory.Service.Models.Input
{
    public record UomFiltersInputModel : BasePaginationRequest
    {
        public string? Search { get; set; } 
    } 
}
