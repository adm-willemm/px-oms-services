using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Models.Responses
{
    public record CaseDetailsCreationOutputModel 
    {
        public string? CaseId { get; set; }
        public SpResponse? Response { get; set; }       
    }

}
