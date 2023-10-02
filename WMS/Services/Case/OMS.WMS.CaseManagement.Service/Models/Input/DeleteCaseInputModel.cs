namespace OMS.WMS.CaseManagement.Service.Models.Input
{
    public record DeleteCaseInputModel : BaseInputModel
    {
        public Guid CaseId { get; set; }
    }
}
