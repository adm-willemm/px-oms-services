using BuildingBlocks.Domain.Models.Request;

namespace OMS.WMS.CaseManagement.Service.Models.Input
{
    public record GetJobCardByFiltersInputModel : BasePaginationRequest
    {
        public string? JobCardTypeIds { get; set; } 
        public string? Search { get; set; } 
    }
}
