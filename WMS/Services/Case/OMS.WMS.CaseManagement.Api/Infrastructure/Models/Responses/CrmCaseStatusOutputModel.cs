using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Models.Responses
{
    public record CrmCaseStatusOutputModel
    {
        public Guid Id { get; set; }

        public string Code { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int SortId { get; set; }

        public bool IsActive { get; set; }

        public DateTimeOffset Created { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTimeOffset? Modified { get; set; }

        public Guid? ModifiedBy { get; set; }

        public ICollection<CRMCaseStatusChange> CRMCaseStatusChanges { get; } = new List<CRMCaseStatusChange>();
        public ICollection<CRMCaseWorkflow> CRMCaseWorkflowFromStatuses { get; } = new List<CRMCaseWorkflow>();
        public ICollection<CRMCaseWorkflow> CRMCaseWorkflowToStatuses { get; } = new List<CRMCaseWorkflow>();

        public ICollection<CRMCase> CRMCases { get; } = new List<CRMCase>();
    }
}
