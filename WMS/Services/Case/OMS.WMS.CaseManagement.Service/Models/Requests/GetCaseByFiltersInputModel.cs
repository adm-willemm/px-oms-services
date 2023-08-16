using BuildingBlocks.Domain.Models.Request;

namespace OMS.WMS.CaseManagement.Service.Models.Requests
{
    public record GetCaseByFiltersInputModel : BasePaginationRequest
    {
        public string? CaseStatusIds { get; set; }
        public string? CaseTypeIds { get; set; }
        public string? Search { get; set; }
    }
}
