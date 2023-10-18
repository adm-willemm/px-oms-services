using BuildingBlocks.Domain.Models.Request;

namespace OMS.WMS.CaseManagement.Service.Models.Input
{
    public record GetJobCardByFiltersInputModel : BasePaginationRequest
    {
        public Guid? AssignedToId { get; set; }
        public string? CurrentStatusIds { get; set; } 
        public string? JobCardTypeIds { get; set; } 
        public string? Search { get; set; } 
    }
}
