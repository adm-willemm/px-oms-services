using BuildingBlocks.Domain.Models.Request;

namespace OMS.WMS.Inventory.Service.Models.Input
{
    public record ProductCsvExportInputModel : BasePaginationRequest
    {
        public bool? IsActive { get; set; }
        public string? ProductStatusIds { get; set; }
        public string? ProductTypeIds { get; set; } 
        public string? CategoryIds { get; set; }   
    }
}
