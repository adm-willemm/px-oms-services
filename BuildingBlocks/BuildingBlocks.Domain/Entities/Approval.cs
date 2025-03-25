using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Approval
{
    public Guid Id { get; set; }

    public int WorkflowTypeId { get; set; }

    public int ApprovalTypeId { get; set; }

    public string Description { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<ApprovalConfig> ApprovalConfigs { get; } = new List<ApprovalConfig>();

    public virtual ICollection<ApprovalPerson> ApprovalPeople { get; } = new List<ApprovalPerson>();

    public virtual ApprovalType ApprovalType { get; set; } = null!;

    public virtual ICollection<CompanyApprovalHeader> CompanyApprovalHeaders { get; } = new List<CompanyApprovalHeader>();

    public virtual ICollection<StockTicketApprovalHeader> StockTicketApprovalHeaders { get; } = new List<StockTicketApprovalHeader>();

    public virtual WorkflowType WorkflowType { get; set; } = null!;
}
