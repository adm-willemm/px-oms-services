using BuildingBlocks.Domain.Models.Request;

namespace OMS.WMS.CaseManagement.Service.Models.Input
{
    public record GetCrmPersonsByFiltersInputModel : BasePaginationRequest
    {
        public Guid? CompanyId { get; set; }
        public string? Search { get; set; }
    }
}
