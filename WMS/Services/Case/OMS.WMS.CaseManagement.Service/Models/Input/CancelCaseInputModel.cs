namespace OMS.WMS.CaseManagement.Service.Models.Input
{
    public record CancelCaseInputModel : BaseInputModel
    {
        public Guid CaseId { get; set; }
        public int ResolutionTypeId { get; set; }
        public string? ResolutionTypeOther { get; set; }
        public string? Comment { get; set; }
    }
}
