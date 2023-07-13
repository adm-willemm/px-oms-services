namespace OMS.WMS.CaseManagement.Api.Infrastructure.Models.Responses
{
    public record CrmServiceTypesOutputModel
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public int SortId { get; set; }
    }
}
