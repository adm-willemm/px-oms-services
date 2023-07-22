namespace OMS.WMS.CaseManagement.Service.Models.Responses
{
    public record CrmRequestTypesOutputModel
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public int SortId { get; set; }
    }
}
