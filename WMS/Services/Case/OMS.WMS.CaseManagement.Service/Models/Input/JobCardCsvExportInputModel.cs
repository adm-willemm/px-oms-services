using BuildingBlocks.Domain.Models.Request;

namespace OMS.WMS.CaseManagement.Service.Models.Input
{
    public record JobCardCsvExportInputModel : BasePaginationRequest 
    {
        public bool? IsActive { get; set; }  
        public string? CurrentStatusIds { get; set; }  
        public string? JobCardTypeIds { get; set; }
    }
}
