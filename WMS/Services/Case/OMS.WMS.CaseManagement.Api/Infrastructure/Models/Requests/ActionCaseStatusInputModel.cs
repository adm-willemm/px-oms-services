using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests
{
    public class ActionCaseStatusInputModel
    {
        public CaseManagementActionEnum Action { get; set; } = 0;
        public CRMCaseStatusDto NewStatus { get; set; } = new CRMCaseStatusDto();
        public Guid CRMCaseId { get; set; }
        /// <summary>
        /// User being assigned-to or the User actioning(open/close) the case
        /// </summary>
        public Guid ContextUserId { get; set; }
        public Guid ModifiedByUserId { get; set; }
        public DateTimeOffset ModifiedDate { get; set; }
    }
}
