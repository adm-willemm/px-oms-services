using BuildingBlocks.Domain;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests
{
    public class UpdateCaseInputModel
    {
        public Guid AssignToUserId { get; set; }
        public Guid ModifiedByUserId { get; set; }
        public DateTimeOffset ModifiedDate { get; set; }
    }
}
