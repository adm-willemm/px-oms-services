using BuildingBlocks.Domain.Models.Request;

namespace OMS.WMS.CaseManagement.Api.Requests.FilterRequests
{
    public class CaseFilterRequest : BasePaginationRequest
    {
        public string? CrmCaseStatusIds { get; set; }
        public string? CrmCaseCategoryIds { get; set; }
        public string? CrmRequestTypeIds { get; set; }
        public string? Search { get; set; } 
    }
}
