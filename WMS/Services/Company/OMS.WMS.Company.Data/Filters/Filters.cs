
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

    public bool MustApplyFilter()
    {
        return
            this.CompanyId.HasValue && (this.CompanyId.Value != Guid.Empty) ||
            this.IsActive.HasValue ||
            this.ContextId.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.TradingAs) ||
            !string.IsNullOrEmpty(this.CompanyName) ||            
            !string.IsNullOrEmpty(this.CKRegNo) ||
            !string.IsNullOrEmpty(this.VatRegNumber) ||
            !string.IsNullOrEmpty(this.RetailerId);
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
    public string TryMatch { get; set; } = "";
    public int? ContextId { get; set; } = null;

    public string AccountNo { get; set; } = "";

    public bool MustApplyFilter()
    {
        return
            this.Id.HasValue && (this.Id.Value != Guid.Empty) ||
            this.CompanyId.HasValue && (this.CompanyId.Value != Guid.Empty) ||
            this.BankId.HasValue && (this.BankId.Value != null) ||
            this.BankAccountTypeId.HasValue && (this.BankAccountTypeId.Value != null) ||
            this.BankBranchId.HasValue && (this.BankBranchId.Value != null) ||
            this.IsActive.HasValue ||
            this.ContextId.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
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
    public int? DocumentCategoryId { get; set; }
    public int? DocumentTypeId { get; set; }
    public bool? IsActive { get; set; } = null;
    public string TryMatch { get; set; } = "";

    public string Description { get; set; } = "";
    public string FileName { get; set; } = "";


    public bool MustApplyFilter()
    {
        return
            this.CompanyId.HasValue && (this.CompanyId.Value != Guid.Empty) ||
             this.DocumentCategoryId.HasValue && (this.DocumentCategoryId.Value != null) ||
              this.DocumentTypeId.HasValue && (this.DocumentTypeId.Value != null) ||
            this.IsActive.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.Description) ||
            !string.IsNullOrEmpty(this.FileName);
    }
}
