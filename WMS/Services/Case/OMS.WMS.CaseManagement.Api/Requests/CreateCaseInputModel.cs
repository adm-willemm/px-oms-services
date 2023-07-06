using BuildingBlocks.Domain;

namespace OMS.WMS.CaseManagement.Api.Request
{
    public class CreateCaseInputModel
    {
        public CRMCase CRMCase { get; set; }
        public Guid AssignToUserId { get; set; }
        public Guid ModifiedByUserId { get; set; }
        public DateTimeOffset ModifiedDate { get; set; }
    }
}
