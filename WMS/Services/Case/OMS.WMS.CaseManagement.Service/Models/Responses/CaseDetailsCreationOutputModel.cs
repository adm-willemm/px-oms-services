namespace OMS.WMS.CaseManagement.Service.Models.Responses
{
    public record CaseDetailsCreationOutputModel
    {
        public string? CaseId { get; set; }
        public SpResponse? Response { get; set; }
    }

}
