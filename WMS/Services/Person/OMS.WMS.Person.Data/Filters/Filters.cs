
using BuildingBlocks.Domain.Enums;
using System.ComponentModel;

namespace OMS.WMS.Person.Data.Filters;

public class GetPersonsFilter
{
    public Guid? PersonId { get; set; } = null;
    public Guid? CompanyId { get; set; } = null;
    public bool? IsActive { get; set; } = null;

    public bool? IsDeleted { get; set; } = null;
    public string TryMatch { get; set; } = "";

    public string FirstName { get; set; } = "";
    public string Surname { get; set; } = "";

    public string OtherName { get; set; } = "";

    public string EmployeeNumber { get; set; } = "";

    public string CompanyName { get; set; } = "";

    public string IDNumber { get; set; } = "";

    public string PassportNumber { get; set; } = "";

    public string Department { get; set; } = "";

    public int? DesignationId { get; set; } = null;

    public int? GenderId { get; set; } = null;

    public int? TitleId { get; set; } = null;

    public DateTime? DateOfBirth { get; set; }

    public bool? IsDriver { get; set; } = null;

    public string LicenceNo { get; set; } = "";

    public string LicenceCode { get; set; } = "";

    public bool? LicenceStatus { get; set; } = null;

    public DateTime? DriversLicenceIssueDate { get; set; }

    public Guid[] PersonIds { get; set; } = new Guid[] { };
    public bool MustApplyFilter()
    {
        return
            this.PersonIds.Length > 0 && this.PersonIds.All(e => !e.Equals(Guid.Empty)) ||
            this.PersonId.HasValue && (this.PersonId.Value != null) ||
            this.CompanyId.HasValue && (this.CompanyId.Value != null) ||
             this.DesignationId.HasValue && (this.DesignationId.Value > 0) ||
              this.GenderId.HasValue && (this.GenderId.Value > 0) ||
               this.TitleId.HasValue && (this.TitleId.Value > 0) ||
            this.IsActive.HasValue ||
             this.IsDeleted.HasValue ||
            this.DateOfBirth.HasValue ||
            this.IsDriver.HasValue ||
             this.LicenceStatus.HasValue ||
             this.DriversLicenceIssueDate.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.FirstName) ||
            !string.IsNullOrEmpty(this.Surname) ||
            !string.IsNullOrEmpty(this.OtherName) ||
            !string.IsNullOrEmpty(this.EmployeeNumber) ||
            !string.IsNullOrEmpty(this.CompanyName) ||
            !string.IsNullOrEmpty(this.IDNumber) ||
            !string.IsNullOrEmpty(this.PassportNumber) ||
             !string.IsNullOrEmpty(this.LicenceNo) ||
              !string.IsNullOrEmpty(this.LicenceCode) ||
            !string.IsNullOrEmpty(this.Department);
    }
}
public class GetContactsDetailsFilter
{
    public Guid? ReferenceId { get; set; } = null;
    public Guid? PersonId { get; set; } = null;
    public Guid? CompanyId { get; set; } = null;
    public bool? IsActive { get; set; } = null;

    public bool? IsPrimary { get; set; } = null;

    public bool? IsDeleted { get; set; } = null;
    public string TryMatch { get; set; } = "";

    public string FirstName { get; set; } = "";
    public string Surname { get; set; } = "";

    public string OtherName { get; set; } = "";

    public string EmployeeNumber { get; set; } = "";

    public string CompanyName { get; set; } = "";

    public string IDNumber { get; set; } = "";

    public string PassportNumber { get; set; } = "";

    public string Department { get; set; } = "";

    public int? ContactDetailTypeId { get; set; }

    public int? ContactTypeId { get; set; }

    public int? GenderId { get; set; } = null;

    public int? TitleId { get; set; } = null;

    public DateTime? DateOfBirth { get; set; }

    public string ContactValue { get; set; } = "";

    public bool MustApplyFilter()
    {
        return
             this.ReferenceId.HasValue && (this.ReferenceId.Value != null) ||
            this.PersonId.HasValue && (this.PersonId.Value != null) ||
            this.CompanyId.HasValue && (this.CompanyId.Value != null) ||
              this.GenderId.HasValue && (this.GenderId.Value > 0) ||
               this.TitleId.HasValue && (this.TitleId.Value > 0) ||
            this.IsActive.HasValue ||
            this.IsPrimary.HasValue ||
             this.IsDeleted.HasValue ||
            this.DateOfBirth.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.FirstName) ||
            !string.IsNullOrEmpty(this.Surname) ||
            !string.IsNullOrEmpty(this.OtherName) ||
            !string.IsNullOrEmpty(this.EmployeeNumber) ||
            !string.IsNullOrEmpty(this.CompanyName) ||
            !string.IsNullOrEmpty(this.IDNumber) ||
            !string.IsNullOrEmpty(this.PassportNumber) ||
            !string.IsNullOrEmpty(this.Department);
    }
}