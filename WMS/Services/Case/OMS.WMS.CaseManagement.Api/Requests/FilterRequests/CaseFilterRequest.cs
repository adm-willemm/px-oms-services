using BuildingBlocks.Domain.Models.Request;

namespace OMS.WMS.CaseManagement.Api.Requests.FilterRequests
{
    public class CaseFilterRequest : BasePaginationRequest 
    {
        public string? Id { get; set; } 
        public string? Predicate { get; set; }
    }
}
