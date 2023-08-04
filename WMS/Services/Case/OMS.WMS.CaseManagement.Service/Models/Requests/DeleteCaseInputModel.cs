namespace OMS.WMS.CaseManagement.Service.Models.Requests
{
    public record DeleteCaseInputModel : BaseInputModel
    {
        public Guid CaseId { get; set; }   
    }
}
