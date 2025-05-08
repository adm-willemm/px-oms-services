using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Company
{
    public Guid Id { get; set; }

    public Guid? ParentCompanyId { get; set; }

    public Guid? BillToParentCompanyId { get; set; }

    public int? ContextId { get; set; }

    public int? CompanyStatusId { get; set; }

    public int? CompanyTypeId { get; set; }

    public string? CKRegNo { get; set; }

    public string? Code { get; set; }

    public string CompanyName { get; set; } = null!;

    public string? TradingAs { get; set; }

    public Guid? RegionId { get; set; }

    public Guid? SalesPersonId { get; set; }

    public int? RouteId { get; set; }

    public string? RefCompanyId { get; set; }

    public bool? IsVatRegistered { get; set; }

    public string? VatRegNumber { get; set; }

    public string? TaxName { get; set; }

    public int? WHTClassId { get; set; }

    public DateTimeOffset? WHTFromDate { get; set; }

    public DateTimeOffset? WHTToDate { get; set; }

    public double? WHTSalesAmount { get; set; }

    public double? WHTValidationAmount { get; set; }

    public string? MerchantId { get; set; }

    public string? HeadOfficeCompId { get; set; }

    public string? SequenceNumber { get; set; }

    public string? LibraryDir { get; set; }

    public bool? BBBEECertificate { get; set; }

    public bool? BBBEEAffidavit { get; set; }

    public int? BBBEECertificateLevel { get; set; }

    public int? BBBEEAffidavitLevel { get; set; }

    public DateTimeOffset? BBBEECertificateDate { get; set; }

    public DateTimeOffset? BBBEECertificateExpiryDate { get; set; }

    public DateTimeOffset? BBBEEAffidavitDate { get; set; }

    public DateTimeOffset? BBBEEAffidavitExpiryDate { get; set; }

    public int? mig_comp_id { get; set; }

    public string? mig_retailer_id { get; set; }

    public string? mig_sales_person { get; set; }

    public string? mig_svc_tech_id { get; set; }

    public string? mig_sales_sup { get; set; }

    public string? mig_keyacc_mngr { get; set; }

    public int? mig_prim_pers_id { get; set; }

    public int? mig_prim_add_id { get; set; }

    public string? mig_prim_user_id { get; set; }

    public string? mig_bus_cat { get; set; }

    public bool? IsDeleted { get; set; }

    public bool? IsExported { get; set; }

    public bool? IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public int? BusinessCategoryId { get; set; }

    public int? VATTypeId { get; set; }

    public int? GroupOptionId { get; set; }

    public int? KeyAccountOptionId { get; set; }

    public string? TINNumber { get; set; }

    public virtual ICollection<Address> Addresses { get; } = new List<Address>();

    public virtual Company? BillToParentCompany { get; set; }

    public virtual BusinessCategory? BusinessCategory { get; set; }

    public virtual ICollection<CRMCase> CRMCases { get; } = new List<CRMCase>();

    public virtual ICollection<CompanyApprovalHeader> CompanyApprovalHeaders { get; } = new List<CompanyApprovalHeader>();

    public virtual ICollection<CompanyBankDetail> CompanyBankDetails { get; } = new List<CompanyBankDetail>();

    public virtual ICollection<CompanyBusinessHour> CompanyBusinessHours { get; } = new List<CompanyBusinessHour>();

    public virtual ICollection<CompanyDocument> CompanyDocuments { get; } = new List<CompanyDocument>();

    public virtual CompanyStatus? CompanyStatus { get; set; }

    public virtual ICollection<CompanyStatusChange> CompanyStatusChanges { get; } = new List<CompanyStatusChange>();

    public virtual CompanyType? CompanyType { get; set; }

    public virtual ICollection<ContactDetail> ContactDetails { get; } = new List<ContactDetail>();

    public virtual Courier? Courier { get; set; }

    public virtual ICollection<CourierDriver> CourierDrivers { get; } = new List<CourierDriver>();

    public virtual GroupOption? GroupOption { get; set; }

    public virtual ICollection<Company> InverseBillToParentCompany { get; } = new List<Company>();

    public virtual ICollection<Company> InverseParentCompany { get; } = new List<Company>();

    public virtual KeyAccountOption? KeyAccountOption { get; set; }

    public virtual Company? ParentCompany { get; set; }

    public virtual Region? Region { get; set; }

    public virtual RetailerProfile? RetailerProfile { get; set; }

    public virtual Route? Route { get; set; }

    public virtual Supplier? Supplier { get; set; }

    public virtual VATType? VATType { get; set; }

    public virtual ICollection<VehicleFuel> VehicleFuels { get; } = new List<VehicleFuel>();

    public virtual ICollection<VehicleRepair> VehicleRepairs { get; } = new List<VehicleRepair>();

    public virtual ICollection<Vehicle> Vehicles { get; } = new List<Vehicle>();
    
    public virtual WHTClass? WHTClass { get; set; }

    public virtual ICollection<Warehouse> Warehouses { get; } = new List<Warehouse>();

    public virtual ICollection<Person> CompanyPersons { get; } = new List<Person>();

    public virtual ICollection<Person> PersonCompanyAccess { get; } = new List<Person>();
}
