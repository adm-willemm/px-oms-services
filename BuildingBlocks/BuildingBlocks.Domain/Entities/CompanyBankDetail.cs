using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CompanyBankDetail
{
    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public Guid? PersonId { get; set; }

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

    public virtual Bank Bank { get; set; } = null!;

    public virtual BankAccountType BankAccountType { get; set; } = null!;

    public virtual BankBranch BankBranch { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;
}
