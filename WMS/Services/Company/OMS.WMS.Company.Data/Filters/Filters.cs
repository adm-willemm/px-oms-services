
using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Company.Data.Filters;

public class GetCompaniesFilter
{
    public Guid? CompanyId { get; set; } = Guid.Empty;
    public bool? IsActive { get; set; } = null;
    public string TryMatch { get; set; } = "";
    public int? ContextId { get; set; } = null;

    public string TradingAs { get; set; } = "";
    public string CompanyName { get; set; } = "";    
    public string CKRegNo { get; set; } = "";
    public string VatRegNumber { get; set; } = "";
    public string RetailerId { get; set; } = "";

    public int? CompanyStatusId { get; set; }

    public Guid? RegionId { get; set; }

    public string RegionName { get; set; } = "";

    public string TaxName { get; set; } = "";
    public int? BusinessCategoryId { get; set; }

    public int? CompanyTypeId { get; set; }

    public bool? IsVATRegistered { get; set; }

    public bool? BBBEECertificate { get; set; }

    public bool? BBBEEAffidavit { get; set; }

    public int? BBBEECertificateLevel { get; set; }

    public int? BBBEEAffidavitLevel { get; set; }

    public DateTimeOffset? BBBEECertificateDate { get; set; }

    public DateTimeOffset? BBBEECertificateExpiryDate { get; set; }

    public DateTimeOffset? BBBEEAffidavitDate { get; set; }

    public DateTimeOffset? BBBEEAffidavitExpiryDate { get; set; }

    public bool MustApplyFilter()
    {
        return
            this.CompanyId.HasValue && (this.CompanyId.Value != Guid.Empty) ||
            this.BusinessCategoryId.HasValue && (this.BusinessCategoryId.Value > 0) ||
            this.CompanyStatusId.HasValue && (this.CompanyStatusId.Value > 0) ||
             this.CompanyTypeId.HasValue && (this.CompanyTypeId.Value > 0) ||
             this.BBBEECertificateLevel.HasValue && (this.BBBEECertificateLevel.Value > 0) ||
             this.BBBEEAffidavitLevel.HasValue && (this.BBBEEAffidavitLevel.Value > 0) ||
            this.RegionId.HasValue && (this.RegionId.Value != Guid.Empty) ||
            this.IsActive.HasValue ||
             this.IsVATRegistered.HasValue ||
              this.BBBEECertificate.HasValue ||
              this.BBBEEAffidavit.HasValue ||
              this.BBBEECertificateDate.HasValue ||
              this.BBBEECertificateExpiryDate.HasValue ||
              this.BBBEEAffidavitDate.HasValue ||
              this.BBBEEAffidavitExpiryDate.HasValue ||
            this.ContextId.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.TradingAs) ||
            !string.IsNullOrEmpty(this.CompanyName) ||            
            !string.IsNullOrEmpty(this.CKRegNo) ||
            !string.IsNullOrEmpty(this.VatRegNumber) ||
            !string.IsNullOrEmpty(this.RetailerId) ||
                 !string.IsNullOrEmpty(this.RegionName) ||
                 !string.IsNullOrEmpty(this.TaxName);
    }
}
public class GetRetailerProfileFilter
{
    public string RetailerId { get; set; }
    public bool? Status { get; set; }
    public int RetailerTypeId { get; set; }
}

public class GetBanksFilter
{
    public int? BankId { get; set; } = null;
    public bool? IsActive { get; set; } = null;
    public string TryMatch { get; set; } = "";
    public int? ContextId { get; set; } = null;

    public string Code { get; set; } = "";
    public string Description { get; set; } = "";

    public bool MustApplyFilter()
    {
        return
            this.BankId.HasValue && (this.BankId.Value != null) ||
            this.IsActive.HasValue ||
            this.ContextId.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.Description);
    }
}

public class GetCompanyBankDetailsFilter
{

    public Guid? Id { get; set; } = Guid.Empty;
    public Guid? CompanyId { get; set; } = Guid.Empty;

    public int? BankId { get; set; } = null;

    public int? BankAccountTypeId { get; set; } = null;

    public int? BankBranchId { get; set; } = null;
    public bool? IsActive { get; set; } = null;

    public bool? IsDeleted { get; set; } = null;

    public bool? IsVerified { get; set; } = null;
    public string TryMatch { get; set; } = "";

    public string AccountNo { get; set; } = "";

    public string BankName { get; set; } = "";

    public string BankBranchName { get; set; } = "";

    public bool MustApplyFilter()
    {
        return
            this.Id.HasValue && (this.Id.Value != Guid.Empty) ||
            this.CompanyId.HasValue && (this.CompanyId.Value != Guid.Empty) ||
            this.BankId.HasValue && (this.BankId.Value != null) ||
            this.BankAccountTypeId.HasValue && (this.BankAccountTypeId.Value != null) ||
            this.BankBranchId.HasValue && (this.BankBranchId.Value != null) ||
            this.IsActive.HasValue ||
            this.IsDeleted.HasValue ||
            this.IsVerified.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
             !string.IsNullOrEmpty(this.BankName) ||
             !string.IsNullOrEmpty(this.BankBranchName) ||
            !string.IsNullOrEmpty(this.AccountNo);
    }
}

public class GetPersonsFilter
{
    public Guid? CompanyId { get; set; } = null;
    public bool? IsActive { get; set; } = null;
    public string TryMatch { get; set; } = "";
    public int? ContextId { get; set; } = null;

    public string FirstName { get; set; } = "";
    public string Surname { get; set; } = "";

    public string OtherName { get; set; } = "";

    public bool MustApplyFilter()
    {
        return
            this.CompanyId.HasValue && (this.CompanyId.Value != null) ||
            this.IsActive.HasValue ||
            this.ContextId.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.FirstName) ||
            !string.IsNullOrEmpty(this.Surname) ||
            !string.IsNullOrEmpty(this.OtherName);
    }
}

public class GetRegionsFilter
{
    public int? CountryId { get; set; } = null;
    public bool? IsActive { get; set; } = null;
    public string TryMatch { get; set; } = "";
    public int? ContextId { get; set; } = null;

    public string Code { get; set; } = "";
    public string Description { get; set; } = "";

    public int? ProvinceId { get; set; } = null;

    public string MagisterialDistrict { get; set; } = "";

    public bool MustApplyFilter()
    {
        return
            this.CountryId.HasValue && (this.CountryId.Value != null) ||
            this.ProvinceId.HasValue && (this.ProvinceId.Value != null) ||
            this.IsActive.HasValue ||
            this.ContextId.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.Code) ||
            !string.IsNullOrEmpty(this.Description) ||
            !string.IsNullOrEmpty(this.MagisterialDistrict);
    }
}

public class GetCompanyDocumentsFilter
{
    public Guid? CompanyId { get; set; } = null;

    public string CompanyName { get; set; } = "";
    public int? DocumentCategoryId { get; set; }
    public int? DocumentTypeId { get; set; }
    public bool? IsActive { get; set; } = null;

    public bool? IsDeleted { get; set; } = null;
    public string TryMatch { get; set; } = "";

    public string Description { get; set; } = "";
    public string FileName { get; set; } = "";

    public string MimeType { get; set; } = "";


    public bool MustApplyFilter()
    {
        return
            this.CompanyId.HasValue && (this.CompanyId.Value != Guid.Empty) ||
             this.DocumentCategoryId.HasValue && (this.DocumentCategoryId.Value != null) ||
              this.DocumentTypeId.HasValue && (this.DocumentTypeId.Value != null) ||
            this.IsActive.HasValue ||
             this.IsDeleted.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.Description) ||
            !string.IsNullOrEmpty(this.CompanyName) ||
             !string.IsNullOrEmpty(this.MimeType) ||
            !string.IsNullOrEmpty(this.FileName);
    }
}


public class GetRetailerTerminalsFilter
{
    public Guid? ReferenceId { get; set; } = null;
    public Guid? CompanyId { get; set; } = null;
    public string CompanyName { get; set; } = "";

    public string TerminalNumber { get; set; } = "";

    public string TemplateName { get; set; } = "";

    public int? TerminalTypeId { get; set; }

    public int? FinancialClassId { get; set; }

    public int? CommissionClassId { get; set; }

    public DateTimeOffset? ActivationDate { get; set; }

    public bool? IsActive { get; set; } = null;

    public bool? IsDeleted { get; set; } = null;
    public string TryMatch { get; set; } = "";


    public bool MustApplyFilter()
    {
        return
            this.ReferenceId.HasValue && (this.ReferenceId.Value != Guid.Empty) ||
            this.CompanyId.HasValue && (this.CompanyId.Value != Guid.Empty) ||
             this.TerminalTypeId.HasValue && (this.TerminalTypeId.Value != null) ||
              this.FinancialClassId.HasValue && (this.FinancialClassId.Value != null) ||
               this.CommissionClassId.HasValue && (this.CommissionClassId.Value != null) ||
               this.ActivationDate.HasValue && (this.ActivationDate.Value != null) ||
            this.IsActive.HasValue ||
             this.IsDeleted.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.TerminalNumber) ||
            !string.IsNullOrEmpty(this.TemplateName) ||
            !string.IsNullOrEmpty(this.CompanyName);
    }
}

public class GetRetailerTellersFilter
{
    public Guid? ReferenceId { get; set; } = null;
    public Guid? CompanyId { get; set; } = null;
    public string CompanyName { get; set; } = "";

    public string TellerType { get; set; } = "";
    public string TellerNumber { get; set; } = "";
    public string TemplateName { get; set; } = "";

    public string DefaultLangCode { get; set; } = "";
    public bool? IsActive { get; set; } = null;

    public bool? IsDeleted { get; set; } = null;

    public bool? IsSST { get; set; } = null;

    public int? FinancialClassId { get; set; } = null;
    public string TryMatch { get; set; } = "";


    public bool MustApplyFilter()
    {
        return
            this.ReferenceId.HasValue && (this.ReferenceId.Value != Guid.Empty) ||
            this.CompanyId.HasValue && (this.CompanyId.Value != Guid.Empty) ||
              this.FinancialClassId.HasValue && (this.FinancialClassId.Value != null) ||
            this.IsActive.HasValue ||
             this.IsDeleted.HasValue ||
             this.IsSST.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.DefaultLangCode) ||
            !string.IsNullOrEmpty(this.TellerType) ||
             !string.IsNullOrEmpty(this.TellerNumber) ||
              !string.IsNullOrEmpty(this.TemplateName) ||
            !string.IsNullOrEmpty(this.CompanyName);
    }
}
public class GetAddressesFilter
{
    public Guid? ReferenceId { get; set; } = null;
    public Guid? CompanyId { get; set; } = null;
    public string CompanyName { get; set; } = "";
    public Guid? PersonId { get; set; } = null;

    public Guid? RegionId { get; set; } = null;

    public string RegionName { get; set; } = "";
    public string City { get; set; } = "";
    public string SalesArea { get; set; } = "";
    public bool? IsActive { get; set; } = null;

    public bool? IsDeleted { get; set; } = null;

    public int? ProvinceId { get; set; } = null;

    public int? AddressTypeId { get; set; } = null;
    public bool? IsPrimary { get; set; } = null;
    public string TryMatch { get; set; } = "";

    public string PostalCode { get; set; } = "";

    public string GPSCoOrdinates { get; set; } = "";

    public string Line1 { get; set; } = "";

    public string Line2 { get; set; } = "";
    public string Line3 { get; set; } = "";
    public string Line4 { get; set; } = "";


    public bool MustApplyFilter()
    {
        return
            this.ReferenceId.HasValue && (this.ReferenceId.Value != Guid.Empty) ||
            this.CompanyId.HasValue && (this.CompanyId.Value != Guid.Empty) ||
              this.PersonId.HasValue && (this.PersonId.Value != null) ||
              this.RegionId.HasValue && (this.RegionId.Value != null) ||
              this.ProvinceId.HasValue && (this.ProvinceId.Value > 0) ||
              this.AddressTypeId.HasValue && (this.AddressTypeId.Value > 0) ||
            this.IsActive.HasValue ||
             this.IsDeleted.HasValue ||
             this.IsPrimary.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.RegionName) ||
            !string.IsNullOrEmpty(this.City) ||
             !string.IsNullOrEmpty(this.SalesArea) ||
              !string.IsNullOrEmpty(this.PostalCode) ||
              !string.IsNullOrEmpty(this.GPSCoOrdinates) ||
              !string.IsNullOrEmpty(this.Line1) ||
              !string.IsNullOrEmpty(this.Line2) ||
              !string.IsNullOrEmpty(this.Line3) ||
              !string.IsNullOrEmpty(this.Line4) ||
            !string.IsNullOrEmpty(this.CompanyName);
    }
}