using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Person
{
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

    public string? mig_pers_type { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public string? EmailAddress { get; set; }

    public string? ContactNumber { get; set; }

    public bool IsDriver { get; set; }

    public string? LicenceNo { get; set; }

    public DateTimeOffset? LicenceIssueDate { get; set; }

    public DateTimeOffset? LicenceExpiryDate { get; set; }

    public bool? LicenceStatus { get; set; }

    public string? LicenceCode { get; set; }

    public string? Comment { get; set; }

    public virtual ICollection<Address> Addresses { get; } = new List<Address>();

    public virtual ICollection<ApprovalPerson> ApprovalPeople { get; } = new List<ApprovalPerson>();

    public virtual ICollection<CRMCaseAssignedToUser> CRMCaseAssignedToUsers { get; } = new List<CRMCaseAssignedToUser>();

    public virtual ICollection<CRMCaseStatusChange> CRMCaseStatusChanges { get; } = new List<CRMCaseStatusChange>();

    public virtual ICollection<CRMCase> CRMCases { get; } = new List<CRMCase>();

    public virtual ICollection<CompanyApprovalEvidence> CompanyApprovalEvidences { get; } = new List<CompanyApprovalEvidence>();

    public virtual ICollection<ContactDetail> ContactDetails { get; } = new List<ContactDetail>();

    public virtual ICollection<CourierDriver> CourierDrivers { get; } = new List<CourierDriver>();

    public virtual ICollection<DailyStartEndTime> DailyStartEndTimes { get; } = new List<DailyStartEndTime>();

    public virtual Designation? Designation { get; set; }

    public virtual ICollection<Device> Devices { get; } = new List<Device>();

    public virtual Gender Gender { get; set; } = null!;

    public virtual ICollection<JobCardStatusChange> JobCardStatusChanges { get; } = new List<JobCardStatusChange>();

    public virtual ICollection<JobCard> JobCards { get; } = new List<JobCard>();

    public virtual ICollection<StockAuditStatusChange> StockAuditStatusChanges { get; } = new List<StockAuditStatusChange>();

    public virtual ICollection<StockAudit> StockAudits { get; } = new List<StockAudit>();

    public virtual ICollection<StockTicketApprovalEvidence> StockTicketApprovalEvidences { get; } = new List<StockTicketApprovalEvidence>();

    public virtual Title Title { get; set; } = null!;

    public virtual ICollection<VehicleAllocation> VehicleAllocations { get; } = new List<VehicleAllocation>();

    public virtual ICollection<VehicleFuel> VehicleFuels { get; } = new List<VehicleFuel>();

    public virtual ICollection<VehicleRepair> VehicleRepairs { get; } = new List<VehicleRepair>();

    public virtual Warehouse? Warehouse { get; set; }

    public virtual ICollection<CRMTeam> CRMTeams { get; } = new List<CRMTeam>();

    public virtual ICollection<Company> Companies { get; } = new List<Company>();

    public virtual ICollection<Company> PersonCompanyAccess { get; } = new List<Company>();

    public virtual ICollection<Warehouse> PersonWarehouseAccess { get; } = new List<Warehouse>();
}
