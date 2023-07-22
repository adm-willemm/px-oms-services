namespace OMS.WMS.CaseManagement.Service.Models.Requests
{
    public class CreateCaseInputModel
    {
        public Guid AssignToUserId { get; set; }
        public Guid ModifiedByUserId { get; set; }
        public DateTimeOffset ModifiedDate { get; set; }
    }
}
