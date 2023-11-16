namespace BuildingBlocks.Domain.Entities;

public partial class Person
{
    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public int? UserProfileId { get; set; }

    public int TitleId { get; set; }

    public int GenderId { get; set; }

    public int? DesignationId { get; set; }

    public string FirstName { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public string OtherName { get; set; } = null!;

    public DateTime? DOB { get; set; }

    public string IDNumber { get; set; } = null!;

    public string PassportNumber { get; set; } = null!;

    public string EmployeeNumber { get; set; } = null!;

    public string Department { get; set; } = null!;

    public int? mig_pers_id { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<ApprovalRequiredAuth> ApprovalRequiredAuths { get; set; } = new List<ApprovalRequiredAuth>();

    public virtual ICollection<CRMCaseAssignedToUser> CRMCaseAssignedToUsers { get; set; } = new List<CRMCaseAssignedToUser>();

    public virtual ICollection<CRMCaseStatusChange> CRMCaseStatusChanges { get; set; } = new List<CRMCaseStatusChange>();

    public virtual ICollection<CRMCase> CRMCases { get; set; } = new List<CRMCase>();

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<CompanyContactPerson> CompanyContactPeople { get; set; } = new List<CompanyContactPerson>();

    public virtual ICollection<CourierDriver> CourierDrivers { get; set; } = new List<CourierDriver>();

    public virtual Designation Designation { get; set; } = null!;

    public virtual ICollection<DeviceUser> DeviceUsers { get; set; } = new List<DeviceUser>();

    public virtual Gender Gender { get; set; } = null!;

    public virtual ICollection<MobileWarehouse> MobileWarehouses { get; set; } = new List<MobileWarehouse>();

    public virtual ICollection<PersonContactDetail> PersonContactDetails { get; set; } = new List<PersonContactDetail>();

    public virtual Title Title { get; set; } = null!;

    public virtual UserProfile? UserProfile { get; set; }

    public virtual ICollection<CRMTeam> CRMTeams { get; set; } = new List<CRMTeam>();

    public virtual ICollection<Company> Companies { get; set; } = new List<Company>();
}
