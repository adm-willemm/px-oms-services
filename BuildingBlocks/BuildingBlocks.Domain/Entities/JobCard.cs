using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class JobCard
{
    public Guid Id { get; set; }

    public Guid CRMCaseId { get; set; }

    public int JobCardTypeId { get; set; }

    public int CurrentStatusId { get; set; }

    public Guid? AssignedToId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Person? AssignedTo { get; set; }

    public virtual CRMCase CRMCase { get; set; } = null!;

    public virtual JobCardStatus CurrentStatus { get; set; } = null!;

    public virtual ICollection<JobCardApproval> JobCardApprovals { get; } = new List<JobCardApproval>();

    public virtual JobCardCaseDetail? JobCardCaseDetail { get; set; }

    public virtual ICollection<JobCardDocument> JobCardDocuments { get; } = new List<JobCardDocument>();

    public virtual ICollection<JobCardOperatingTime> JobCardOperatingTimes { get; } = new List<JobCardOperatingTime>();

    public virtual ICollection<JobCardStatusChange> JobCardStatusChanges { get; } = new List<JobCardStatusChange>();

    public virtual JobCardType JobCardType { get; set; } = null!;

    public virtual ICollection<QuestionnaireResponse> QuestionnaireResponses { get; } = new List<QuestionnaireResponse>();

    public virtual ICollection<Photo> Photos { get; } = new List<Photo>();

    public virtual ICollection<StockTicket> StockTickets { get; } = new List<StockTicket>();
}
