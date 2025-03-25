using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CompanyBankDetailAudit
{
    public Guid HistoryId { get; set; }

    public int? VersionId { get; set; }

    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public int BankId { get; set; }

    public int BankBranchId { get; set; }

    public int BankAccountTypeId { get; set; }

    public string AccountNo { get; set; } = null!;

    public bool IsVerified { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Bank? Bank { get; set; }

    public virtual BankAccountType? BankAccountType { get; set; }

    public virtual BankBranch? BankBranch { get; set; }

    public virtual Company? Company { get; set; }
}
