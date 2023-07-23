using BuildingBlocks.Domain.Models.Request;

namespace OMS.WMS.CaseManagement.Service.Models.Requests
{
    public record GetCaseByFiltersInputModel : BasePaginationRequest
    {
        public string? CrmCaseStatusIds { get; set; }
        public string? CrmCaseCategoryIds { get; set; }
        public string? CrmRequestTypeIds { get; set; }
        public string? Search { get; set; }
    }
}
