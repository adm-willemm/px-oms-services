using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class RetailerTellerAudit
{
    public Guid HistoryId { get; set; }

    public int VersionId { get; set; }

    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public string TellerNumber { get; set; } = null!;

    public int TellerTypeId { get; set; }

    public int? TemplateId { get; set; }

    public string DefaultLangCode { get; set; } = null!;

    public string FinancialClass { get; set; } = null!;

    public int? TellerSSTId { get; set; }

    public int? mig_tell_id { get; set; }

    public int? mig_comp_id { get; set; }

    public string? mig_status { get; set; }

    public string? mig_user_id { get; set; }

    public string? mig_user_name { get; set; }

    public string? mig_pwd { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
}
