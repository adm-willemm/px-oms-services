using BuildingBlocks.Domain.Models.Request;

namespace OMS.WMS.CaseManagement.Service.Models.Input
{
    public record GetCaseByFiltersInputModel : BasePaginationRequest
    {
        public string CaseStatusIds { get; set; } = string.Empty;
        public string CaseTypeIds { get; set; } = string.Empty;
        public string Search { get; set; } = string.Empty;
    }
}
