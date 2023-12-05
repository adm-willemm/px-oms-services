using BuildingBlocks.Domain.Models.Request;

namespace OMS.WMS.CaseManagement.Service.Models.Input
{
    public record CaseCsvExportInputModel : BasePaginationRequest
    {
        public bool? IsActive { get; set; }  
        public string? CaseStatusIds { get; set; } 
        public string? CaseTypeIds { get; set; }
    }
}
