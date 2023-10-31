namespace BuildingBlocks.Domain.Entities;

public partial class Company
{
    public Guid Id { get; set; }

    public Guid? ParentCompanyId { get; set; }

    public Guid? BillToParentCompanyId { get; set; }
    public int ContextId { get; set; } = 0;
    public int CompanyTypeId { get; set; }

    public string CKRegNo { get; set; } = null!;

    public string Code { get; set; } = null!;

    public string CompanyName { get; set; } = null!;

    public string TradingAs { get; set; } = null!;

    public Guid? RegionId { get; set; }

    public Guid? SalesPersonId { get; set; }

    public int RouteId { get; set; } = 0;

    public string RefCompanyId { get; set; } = null!;

    public string BusinessCategory { get; set; } = null!;

    public bool IsVatRegistered { get; set; }

    public string VatRegNumber { get; set; } = null!;

    public string TaxName { get; set; } = null!;

    public string MerchantId { get; set; } = null!;

    public string? HeadOfficeCompId { get; set; }

    public string? SequenceNumber { get; set; }

    public string LibraryDir { get; set; } = null!;

    public bool BBBEECertificate { get; set; }

    public bool BBBEEAffidavit { get; set; }

    public DateTimeOffset? BBBEECertificateDate { get; set; }

    public DateTimeOffset? BBBEECertificateExpiryDate { get; set; }

    public DateTimeOffset? BBBEEAffidavitDate { get; set; }

    public DateTimeOffset? BBBEEAffidavitExpiryDate { get; set; }

    public string? EvoClientId { get; set; }

    public string? EvoIntegrated { get; set; }

    public int? mig_comp_id { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsExported { get; set; }

    public bool? IsActive { get; set; } = null;

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Company? BillToParentCompany { get; set; }

    public virtual ICollection<CRMCase> CRMCases { get; set; } = new List<CRMCase>();

    public virtual ICollection<CompanyAddress> CompanyAddresses { get; set; } = new List<CompanyAddress>();

    public virtual ICollection<CompanyBankDetail> CompanyBankDetails { get; set; } = new List<CompanyBankDetail>();

    public virtual ICollection<CompanyContactPerson> CompanyContactPeople { get; set; } = new List<CompanyContactPerson>();

    public virtual ICollection<CompanyDocument> CompanyDocuments { get; set; } = new List<CompanyDocument>();

    public virtual CompanyType CompanyType { get; set; } = null!;

    public virtual Courier? Courier { get; set; }

    public virtual ICollection<Device> Devices { get; set; } = new List<Device>();

    public virtual ICollection<Company> InverseBillToParentCompany { get; set; } = new List<Company>();

    public virtual ICollection<Company> InverseParentCompany { get; set; } = new List<Company>();

    public virtual Company? ParentCompany { get; set; }

    public virtual ICollection<Person> PeopleNavigation { get; set; } = new List<Person>();

    public virtual Region? Region { get; set; }

    public virtual RetailerProfile? RetailerProfile { get; set; }

    public virtual Route Route { get; set; } = null!;

    public virtual Supplier? Supplier { get; set; }

    public virtual ICollection<Warehouse> Warehouses { get; set; } = new List<Warehouse>();

    public virtual ICollection<ContactDetail> ContactDetails { get; set; } = new List<ContactDetail>();

    public virtual ICollection<Person> People { get; set; } = new List<Person>();
}
