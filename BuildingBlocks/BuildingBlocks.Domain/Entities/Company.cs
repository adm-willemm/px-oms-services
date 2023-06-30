using BuildingBlocks.Domain.Entities.CaseEntities;
using BuildingBlocks.Domain.Entities.RetailerEntities;
using BuildingBlocks.Domain.Entities.WareHouseEntities;

namespace BuildingBlocks.Domain.Entities;

public partial class Company
{
    public Guid Id { get; set; }

    public Guid? ParentCompanyId { get; set; }

    public Guid? BillToParentCompanyId { get; set; }

    public int CompanyTypeId { get; set; }

    public string CKRegNo { get; set; } = null!;

    public string Code { get; set; } = null!;

    public string RetailerName { get; set; } = null!;

    public string TradingAs { get; set; } = null!;

    public Guid RegionId { get; set; }

    public string RefCompanyId { get; set; } = null!;

    public string BusinessCategory { get; set; } = null!;

    public bool IsVatRegistered { get; set; }

    public string VatRegNumber { get; set; } = null!;

    public string TaxName { get; set; } = null!;

    public string MerchantId { get; set; } = null!;

    public string? HeadOfficeCompId { get; set; }

    public string? SequenceNumber { get; set; }

    public string LibraryDir { get; set; } = null!;

    public string? BBBEECertificate { get; set; }

    public string? BBBEEAffidavit { get; set; }

    public string? EvoClientId { get; set; }

    public string? EvoIntegrated { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsExported { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
    public virtual ICollection<CRMCaseWorkflow> CRMCaseWorkflows { get; } = new List<CRMCaseWorkflow>();

    public virtual ICollection<CRMCase> CRMCases { get; } = new List<CRMCase>();

    public virtual ICollection<CompanyAddress> CompanyAddresses { get; } = new List<CompanyAddress>();

    public virtual ICollection<CompanyContactPerson> CompanyContactPeople { get; } = new List<CompanyContactPerson>();

    public virtual ICollection<CompanyDocument> CompanyDocuments { get; } = new List<CompanyDocument>();

    public virtual CompanyType CompanyType { get; set; } = null!;

    public virtual Courier? Courier { get; set; }

    public virtual ICollection<Device> Devices { get; } = new List<Device>();

    public virtual ICollection<Company> InverseParentCompany { get; } = new List<Company>();

    public virtual Company? ParentCompany { get; set; }

    public virtual ICollection<Person> PeopleNavigation { get; } = new List<Person>();

    public virtual Region Region { get; set; } = null!;

    public virtual RetailerProfile? RetailerProfile { get; set; }

    public virtual Supplier? Supplier { get; set; }

    public virtual ICollection<WareHouse> Warehouses { get; } = new List<WareHouse>();

    public virtual ICollection<ContactDetail> ContactDetails { get; } = new List<ContactDetail>();

    public virtual ICollection<Person> People { get; } = new List<Person>();
}
