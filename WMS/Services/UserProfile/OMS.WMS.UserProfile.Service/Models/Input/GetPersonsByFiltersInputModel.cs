using BuildingBlocks.Domain.Models.Request;

namespace OMS.WMS.UserProfile.Service.Models.Input
{
    public record GetPersonsByFiltersInputModel : BasePaginationRequest
    {
        public Guid? CompanyId { get; set; }
        public string? Search { get; set; }
    }
}
