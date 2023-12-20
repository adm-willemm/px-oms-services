
using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Person.Data.Filters;

public class GetPersonsFilter
{
    public Guid? PersonId { get; set; } = Guid.Empty;
    public bool? IsActive { get; set; } = null;    
    public int? ContextId { get; set; } = null;   
    public string FirstName { get; set; } = "";    
    public string Surname { get; set; } = "";
    public string IDNumber { get; set; } = "";
    public string EmployeeNumber { get; set; } = "";
    public string Company { get; set; } = "";

    public Guid? CompanyId { get; set; } = Guid.Empty;

    public bool MustApplyFilter()
    {
        return
            this.PersonId.HasValue && (this.PersonId.Value != Guid.Empty) ||
            this.CompanyId.HasValue && (this.CompanyId.Value != Guid.Empty) ||
            this.IsActive.HasValue ||
            this.ContextId.HasValue||            
            !string.IsNullOrEmpty(this.FirstName) ||            
            !string.IsNullOrEmpty(this.Surname) ||
            !string.IsNullOrEmpty(this.IDNumber) ||
            !string.IsNullOrEmpty(this.EmployeeNumber) ||
            !string.IsNullOrEmpty(this.Company);
    }
}
