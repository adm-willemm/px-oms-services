using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class PersonAudit
{
    public Guid HistoryId { get; set; }

    public int? VersionId { get; set; }

    public Guid Id { get; set; }

    public int? UserProfileId { get; set; }

    public int TitleId { get; set; }

    public int GenderId { get; set; }

    public int? DesignationId { get; set; }

    public string FirstName { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public string? OtherName { get; set; }

    public DateTime? DOB { get; set; }

    public string? IDNumber { get; set; }

    public string? PassportNumber { get; set; }

    public DateTime? PassportExpiryDate { get; set; }

    public string? PermitType { get; set; }

    public DateTime? PermitExpiryDate { get; set; }

    public string? PermitConditions { get; set; }

    public DateTime? PermitDateIssued { get; set; }

    public string? EmployeeNumber { get; set; }

    public string? Department { get; set; }

    public Guid? ids_usr_sub { get; set; }

    public int? mig_comp_id { get; set; }

    public int? mig_pers_id { get; set; }

    public string? EmailAddress { get; set; }

    public string? ContactNumber { get; set; }

    public bool? IsDriver { get; set; }

    public string? LicenceNo { get; set; }

    public DateTimeOffset? LicenceIssueDate { get; set; }

    public DateTimeOffset? LicenceExpiryDate { get; set; }

    public bool? LicenceStatus { get; set; }

    public string? LicenceCode { get; set; }

    public string? Comment { get; set; }

    public string? mig_pers_type { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Designation? Designation { get; set; }

    public virtual Gender? Gender { get; set; }

    public virtual Title? Title { get; set; }

}
