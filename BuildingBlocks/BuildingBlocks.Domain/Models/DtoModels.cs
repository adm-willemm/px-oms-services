using BuildingBlocks.Domain.Entities;
using System.Text.Json.Serialization;

namespace BuildingBlocks.Domain.Models;

public class PaginationModel
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    /// <summary>
    /// order-by string specifier
    /// comma-separated sorting instruction, format: {field}|{optional: asc/desc}, ... defaults to "asc" if sort-direction not specified
    /// </summary>
    public string SortBy { get; set; } = "";
}

public class AccountingPeriodDto : BaseDtoType<AccountingPeriodDto, Entities.AccountingPeriod>
{
    public int Year { get; set; }
    public string PeriodNo { get; set; } = null!;
    public DateTimeOffset ClosingDate { get; set; }
    public bool IsClosed { get; set; }

    public IList<StockTakeDto> StockTakes { get; set; } = new List<StockTakeDto>();
}
public class AddressDto : BaseDtoType<AddressDto, Entities.Address>
{
    public Guid RegionId { get; set; }
    public string Line1 { get; set; } = null!;
    public string Line2 { get; set; } = null!;
    public string Line3 { get; set; } = null!;
    public string Line4 { get; set; } = null!;
    public string PostalCode { get; set; } = null!;
    public string? City { get; set; }
    public int? ProvinceId { get; set; }
    public string GPSCoOrdinates { get; set; } = null!;
    public string? SalesArea { get; set; } = null!;
    public int? mig_addr_id { get; set; }
    public Guid? CompanyId { get; set; }
    public Guid? PersonId { get; set; }
    public int? AddressTypeId { get; set; }
    public bool? IsPrimary { get; set; }

    [JsonIgnore]
    public IList<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>(); 
    [JsonIgnore]
    public ProvinceDto? Province { get; set; }
    [JsonIgnore]
    public CompanyDto? Company { get; set; }
    [JsonIgnore]
    public PersonDto? Person { get; set; }
    [JsonIgnore]
    public AddressTypeDto? AddressType { get; set; }
}
public class AddressTypeDto : BaseDtoReferenceType<AddressTypeDto, Entities.AddressType>
{
    [JsonIgnore]
    public List<AddressDto> CompanyAddresses { get; set; } = new List<AddressDto>();
}
public class ApprovalEvidenceDto : BaseDtoType<ApprovalEvidenceDto, Entities.ApprovalEvidence>
{
    public Guid ApprovalHeaderId { get; set; }
    public Guid ApprovalRequiredAuthId { get; set; }
    public int ApprovalEvidenceStatusId { get; set; }
    public string ActionRequestUrl { get; set; } = null!;
    public string DigitalSignature { get; set; } = null!;
    public string? Note { get; set; }

    public IList<ApprovalEvidenceStatusChangeDto> ApprovalEvidenceStatusChanges { get; set; } = new List<ApprovalEvidenceStatusChangeDto>();
    public ApprovalHeaderDto ApprovalHeader { get; set; } = null!;
    public ApprovalRequiredAuthDto ApprovalRequiredAuth { get; set; } = null!;
    public IList<JobCardApprovalDto> JobCardApprovals { get; set; } = new List<JobCardApprovalDto>();
    public IList<StockTakeApprovalDto> StockTakeApprovals { get; set; } = new List<StockTakeApprovalDto>();
    public IList<StockTicketApprovalDto> StockTicketApprovals { get; set; } = new List<StockTicketApprovalDto>();
}
public class ApprovalEvidenceStatusDto : BaseDtoReferenceType<ApprovalEvidenceStatusDto, Entities.ApprovalEvidenceStatus>
{
    public List<ApprovalEvidenceStatusChangeDto> ApprovalEvidenceStatusChanges { get; set; } = new List<ApprovalEvidenceStatusChangeDto>();
}
public class ApprovalEvidenceStatusChangeDto : BaseDtoType<ApprovalEvidenceStatusChangeDto, Entities.ApprovalEvidenceStatusChange>
{
    public Guid ApprovalHeaderId { get; set; }
    public Guid ApprovalEvidenceId { get; set; }
    public int ApprovalEvidenceStatusId { get; set; }
    public string Note { get; set; } = null!;
    public int SortId { get; set; } = 0;

    public IList<ApprovalEvidenceStatusChangeDto> ApprovalEvidenceStatusChanges { get; } = new List<ApprovalEvidenceStatusChangeDto>();

    public IList<ApprovalRequiredAuthDto> ApprovalRequiredAuths { get; } = new List<ApprovalRequiredAuthDto>();

    public ApprovalTypeDto ApprovalType { get; set; } = null!;

    public JobCardApprovalHeaderDto? JobCardApprovalHeader { get; set; }

    public IList<StockTakeApprovalDto> StockTakeApprovals { get; } = new List<StockTakeApprovalDto>();

    public StockTicketApprovalHeaderDto? StockTicketApprovalHeader { get; set; }

    public WarehouseDto? Warehouse { get; set; }
}
public class ApprovalHeaderDto : BaseDtoType<ApprovalHeaderDto, Entities.ApprovalHeader>
{
    public Guid? WarehouseId { get; set; }
    public int ApprovalTypeId { get; set; }
    public string? Description { get; set; }

    public IList<ApprovalEvidenceStatusChangeDto> ApprovalEvidenceStatusChanges { get; set; } = new List<ApprovalEvidenceStatusChangeDto>();
    public IList<ApprovalEvidenceDto> ApprovalEvidences { get; set; } = new List<ApprovalEvidenceDto>();
    public IList<ApprovalRequiredAuthDto> ApprovalRequiredAuths { get; set; } = new List<ApprovalRequiredAuthDto>();
    public ApprovalTypeDto ApprovalType { get; set; } = null!;
    public JobCardApprovalHeaderDto? JobCardApprovalHeader { get; set; }
    public IList<StockTakeApprovalDto> StockTakeApprovals { get; set; } = new List<StockTakeApprovalDto>();
    public StockTicketApprovalHeaderDto? StockTicketApprovalHeader { get; set; }
    public WarehouseDto? Warehouse { get; set; }
}
public class ApprovalRequiredAuthDto : BaseDtoType<ApprovalRequiredAuthDto, Entities.ApprovalRequiredAuth>
{
    public Guid ApprovalHeaderId { get; set; }
    public Guid PersonId { get; set; }
    public int Weight { get; set; }

    public IList<ApprovalEvidenceDto> ApprovalEvidences { get; set; } = new List<ApprovalEvidenceDto>();
    public ApprovalHeaderDto ApprovalHeader { get; set; } = null!;
    public PersonDto Person { get; set; } = null!;
}
public class ApprovalTypeDto : BaseDtoReferenceType<ApprovalTypeDto, Entities.ApprovalType>
{
    public List<ApprovalHeaderDto> ApprovalHeaders { get; set; } = new List<ApprovalHeaderDto>();
}
public class BankDto : BaseDtoReferenceType<BankDto, Entities.Bank>
{
    [JsonIgnore]
    public IList<CompanyBankDetailDto> CompanyBankDetails { get; set; } = new List<CompanyBankDetailDto>();
}
public partial class BankAccountTypeDto : BaseDtoReferenceType<BankAccountTypeDto, Entities.BankAccountType>
{
    [JsonIgnore]
    public IList<CompanyBankDetailDto> CompanyBankDetails { get; set; } = new List<CompanyBankDetailDto>();
}
public partial class BankBranchDto : BaseDtoReferenceType<BankBranchDto, Entities.BankBranch>
{
    public IList<CompanyBankDetailDto> CompanyBankDetails { get; set; } = new List<CompanyBankDetailDto>();
}
public class BarcodeDto : BaseDtoType<BarcodeDto, Entities.Barcode>
{
    public int BarcodeTypeId { get; set; }
    public string Value { get; set; } = null!;

    public BarcodeTypeDto BarcodeType { get; set; } = null!;
    public List<DocumentBarcodeDto> DocumentBarcodes { get; set; } = new List<DocumentBarcodeDto>();
    public List<InventoryBarcodeDto> InventoryBarcodes { get; set; } = new List<InventoryBarcodeDto>();
    public List<WarehouseBarcodeDto> WarehouseBarcodes { get; set; } = new List<WarehouseBarcodeDto>();
    public List<WarehouseLocationBarcodeDto> WarehouseLocationBarcodes { get; set; } = new List<WarehouseLocationBarcodeDto>();
    public List<PhotoDto> Photos { get; set; } = new List<PhotoDto>();
    public List<ProductDto> Products { get; set; } = new List<ProductDto>();
}
public class BarcodeTypeDto : BaseDtoReferenceType<BarcodeTypeDto, Entities.BarcodeType>
{
    public List<BarcodeDto> Barcodes { get; set; } = new List<BarcodeDto>();
}
public class CompanyDto : BaseDtoType<CompanyDto, Entities.Company>
{
    public new bool IsActive { get; set; } = true;
    public Guid? ParentCompanyId { get; set; }    
    public Guid? BillToParentCompanyId { get; set; }
    public int ContextId { get; set; } = 0;
    public int CompanyTypeId { get; set; }
    public string CKRegNo { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string CompanyName { get; set; } = null!;
    public string TradingAs { get; set; } = null!;
    public Guid? RegionId { get; set; }
    public int RouteId { get; set; }
    public string RefCompanyId { get; set; } = null!;
    public int? BusinessCategoryId { get; set; } = null!;   
    public bool IsVatRegistered { get; set; }
    public string VatRegNumber { get; set; } = null!;
    public string TaxName { get; set; } = null!;
    public string MerchantId { get; set; } = null!;
    public string? HeadOfficeCompId { get; set; }
    public string? SequenceNumber { get; set; }
    public string LibraryDir { get; set; } = null!;
    public bool BBBEECertificate { get; set; }
    public bool BBBEEAffidavit { get; set; }
    public int BBBEECertificateLevel { get; set; }
    public int BBBEEAffidavitLevel { get; set; }
    public DateTimeOffset? BBBEECertificateDate { get; set; }
    public DateTimeOffset? BBBEECertificateExpiryDate { get; set; }
    public DateTimeOffset? BBBEEAffidavitDate { get; set; }
    public DateTimeOffset? BBBEEAffidavitExpiryDate { get; set; } 
    public int? mig_comp_id { get; set; }
    public bool IsExported { get; set; }
    
    [JsonIgnore]
    public BusinessCategoryDto? BusinessCategory { get; set; }
    [JsonIgnore]
    public IList<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>();
    [JsonIgnore]
    public IList<AddressDto> Addresses { get; set; } = new List<AddressDto>();
    [JsonIgnore]
    public IList<CompanyBankDetailDto> CompanyBankDetails { get; set; } = new List<CompanyBankDetailDto>();
    //[JsonIgnore]
    //public IList<CompanyContactPersonDto> CompanyContactPeople { get; set; } = new List<CompanyContactPersonDto>();
    [JsonIgnore]
    public IList<CompanyDocumentDto> CompanyDocuments { get; set; } = new List<CompanyDocumentDto>();

    [JsonIgnore]
    public CompanyTypeDto? CompanyType { get; set; }
    [JsonIgnore]
    public CourierDto? Courier { get; set; }
    [JsonIgnore]
    public IList<CourierDriverDto>? CourierDrivers { get; } = null;
    [JsonIgnore]
    public CompanyDto? BillToParentCompany { get; set; }
    [JsonIgnore]
    public CompanyDto? ParentCompany { get; set; }
    [JsonIgnore]
    public IList<CompanyDto> BillToParentOfCompanies { get; set; } = new CompanyDto[] { }.ToList();
    [JsonIgnore]
    public IList<CompanyDto> ParentOfCompanies { get; set; } = new CompanyDto[] { }.ToList();
    [JsonIgnore]
    public IList<PersonDto> PeopleNavigation { get; set; } = new List<PersonDto>();
    [JsonIgnore]
    public RegionDto? Region { get; set; }
    [JsonIgnore]
    public RetailerProfileDto? RetailerProfile { get; set; }
    [JsonIgnore]
    public RouteDto? Route { get; set; }
    [JsonIgnore]
    public SupplierDto? Supplier { get; set; }
    [JsonIgnore]
    public IList<WarehouseDto> Warehouses { get; set; } = new List<WarehouseDto>();
    [JsonIgnore]
    public IList<ContactDetailDto> ContactDetails { get; set; } = new List<ContactDetailDto>();
    [JsonIgnore]
    public IList<PersonDto> People { get; set; } = new List<PersonDto>();
}
//public class AddressDto : BaseDtoType<AddressDto, Entities.Address>
//{
//    public Guid CompanyId { get; set; }
//    public Guid AddressId { get; set; }
//    public int AddressTypeId { get; set; }
//    public bool IsPrimary { get; set; }

//    [JsonIgnore]
//    public AddressDto? Address { get; set; } = null!;
//    [JsonIgnore]
//    public AddressTypeDto? AddressType { get; set; } = null!;
//    [JsonIgnore]
//    public CompanyDto? Company { get; set; } = null!;
//}

public partial class CompanyBankDetailDto : BaseDtoType<CompanyBankDetailDto, Entities.CompanyBankDetail>
{

    public Guid CompanyId { get; set; }    

    public int BankId { get; set; }

    public int BankBranchId { get; set; }

    public int BankAccountTypeId { get; set; }

    public string AccountNo { get; set; } = null!;

    public bool IsVerified { get; set; }
}

public partial class CompanyDocumentDto : BaseDtoType<CompanyDocumentDto, Entities.CompanyDocument>
{
    public Guid CompanyId { get; set; }
    public Guid DocumentId { get; set; }
    public Guid ReferenceNo { get; set; }

    [JsonIgnore]
    public CompanyDto Company { get; set; } = null!;
    public DocumentDto Document { get; set; } = null!;
}
public partial class CompanyTypeDto : BaseDtoReferenceType<CompanyTypeDto, Entities.CompanyType>
{
    [JsonIgnore]
    public IList<CompanyDto> Companies { get; set; } = new List<CompanyDto>();
}


public partial class OnlineTypeDto : BaseDtoReferenceType<OnlineTypeDto, Entities.OnlineType>
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public IList<RetailerProfileDto> Retailers { get; set; } = new List<RetailerProfileDto>();
}

public partial class ITCRiskTypeDto : BaseDtoReferenceType<ITCRiskTypeDto, Entities.ITCRiskType>
{
    [JsonIgnore]
    public IList<RetailerProfileDto> Retailers { get; set; } = new List<RetailerProfileDto>();
}

public partial class CashingTypeDto : BaseDtoReferenceType<CashingTypeDto, Entities.CashingType>
{
    [JsonIgnore]
    public IList<RetailerProfileDto> Retailers { get; set; } = new List<RetailerProfileDto>();
}
public partial class BusinessCategoryDto : BaseDtoReferenceType<BusinessCategoryDto, Entities.BusinessCategory>
{
    [JsonIgnore]
    public IList<CompanyDto> Companies { get; set; } = new List<CompanyDto>();
}
public class CacheKeyDto : BaseDtoType<CacheKeyDto, Entities.CacheKey>
{
    public string KeyName { get; set; } = null!;
    public string KeyValue { get; set; } = null!;
}
public class ContactDetailDto : BaseDtoType<ContactDetailDto, Entities.ContactDetail>
{
    public int ContactDetailTypeId { get; set; }
    public string ContactValue { get; set; } = null!;

    public ContactDetailTypeDto ContactDetailType { get; set; } = null!;
    //public IList<PersonContactDetailDto> PersonContactDetails { get; set; } = new List<PersonContactDetailDto>();
    [JsonIgnore]
    public IList<CompanyDto> Companies { get; set; } = new List<CompanyDto>();
}
public class ContactDetailTypeDto : BaseDtoReferenceType<ContactDetailTypeDto, Entities.ContactDetailType>
{
    [JsonIgnore]
    public List<ContactDetailDto> ContactDetails { get; set; } = new List<ContactDetailDto>();
}
public class ContactTypeDto : BaseDtoReferenceType<ContactTypeDto, Entities.ContactType>
{
    //[JsonIgnore]
    //public IList<CompanyContactPersonDto> CompanyContactPeople { get; set; } = new List<CompanyContactPersonDto>();
}
public class CountryDto : BaseDtoReferenceType<CountryDto, Entities.Country>
{
    public string CultureInfo { get; set; } = null!;

    [JsonIgnore]
    public List<ProvinceDto> Provinces { get; set; } = new List<ProvinceDto>();
    [JsonIgnore]
    public List<RegionDto> Regions { get; set; } = new List<RegionDto>();
}
public class CourierDto : BaseDtoType<CourierDto, Entities.Courier>
{
    public Guid CompanyId { get; set; }
    public bool HasSLA { get; set; }

    [JsonIgnore]
    public CompanyDto Company { get; set; } = null!;
}
public class CourierDriverDto : BaseDtoType<CourierDriverDto, Entities.CourierDriver>
{
    public Guid CourierId { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid PersonId { get; set; }

    public string IdCardScan { get; set; } = "";
    public string CellNumber { get; set; } = null!;

    [JsonIgnore]
    public CompanyDto? Courier { get; set; } = null;
    [JsonIgnore]
    public PersonDto? Person { get; set; } = null;
    [JsonIgnore]
    public WarehouseDto? Warehouse { get; set; } = null;
}
public class CRMCaseDto : BaseDtoType<CRMCaseDto, Entities.CRMCase>
{
    public int CRMCaseStatusId { get; set; }

    public int CRMCaseTypeId { get; set; }

    public int CRMCasePriorityId { get; set; }

    public int CRMCaseServiceTypeId { get; set; }

    public int CRMCaseRequestTypeId { get; set; }

    public int CRMCaseCategoryId { get; set; }

    public int CRMCaseItemId { get; set; }

    public int? CRMCaseProblemTypeId { get; set; }

    public string? CRMCaseProblemTypeOther { get; set; } = null!;

    public int? CRMCaseProblemReasonId { get; set; }

    public string? CRMCaseProblemReasonOther { get; set; } = null!;

    public int? CRMCaseResolutionTypeId { get; set; }

    public string? CRMCaseResolutionTypeOther { get; set; } = null!;

    public Guid? CompanyId { get; set; }

    public Guid? CompanyContactPersonId { get; set; }

    public Guid? CompanyAddressId { get; set; }

    public string ReferenceNo { get; set; } = null!;

    public string CustReferenceNo { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string? ProblemDetail { get; set; }

    public Guid? ReferenceCRMCaseId { get; set; }

    public Guid? AssignedTeamId { get; set; }
    public Guid? AssignedPersonId { get; set; }

    public int? CurrentStatusId { get; set; }

    public double MTTRES { get; set; }

    public double MTTRSLV { get; set; }

    public double MTTCLS { get; set; }

    public double MTTVRFY { get; set; }

    [JsonIgnore]
    public CRMCaseAssignedToTeamDto? CRMCaseAssignedToTeam { get; set; }
    [JsonIgnore]
    public CRMCaseAssignedToUserDto? CRMCaseAssignedToUser { get; set; }
    [JsonIgnore]
    public CRMCaseCategoryDto? CRMCaseCategory { get; set; } = null!;
    [JsonIgnore]
    public IList<CRMCaseDocumentDto> CRMCaseDocuments { get; set; } = new List<CRMCaseDocumentDto>();
    [JsonIgnore]
    public IList<CRMCaseNoteDto> CRMCaseNotes { get; set; } = new List<CRMCaseNoteDto>();
    [JsonIgnore]
    public CRMCasePriorityDto? CRMCasePriority { get; set; } = null!;
    [JsonIgnore]
    public CRMCaseProblemReasonDto? CRMCaseProblemReason { get; set; } = null!;
    [JsonIgnore]
    public CRMCaseProblemTypeDto? CRMCaseProblemType { get; set; } = null!;
    [JsonIgnore]
    public CRMCaseRequestTypeDto? CRMCaseRequestType { get; set; } = null!;
    [JsonIgnore]
    public CRMCaseResolutionTypeDto? CRMCaseResolutionType { get; set; } = null!;
    [JsonIgnore]
    public CRMCaseServiceTypeDto? CRMCaseServiceType { get; set; } = null!;
    [JsonIgnore]
    public CRMCaseStatusDto? CRMCaseStatus { get; set; } = null!;
    [JsonIgnore]
    public IList<CRMCaseStatusChangeDto> CRMCaseStatusChanges { get; set; } = new List<CRMCaseStatusChangeDto>();
    [JsonIgnore]
    public CRMCaseTypeDto? CRMCaseType { get; set; } = null!;
    [JsonIgnore]
    public CompanyDto? Company { get; set; }
    [JsonIgnore]
    public AddressDto? CompanyAddress { get; set; }
    [JsonIgnore]
    public PersonDto? CompanyContactPerson { get; set; }
    [JsonIgnore]
    public IList<JobCardDto> JobCards { get; set; } = new List<JobCardDto>();
}
public class CRMCaseCategoryDto : BaseDtoReferenceType<CRMCaseCategoryDto, Entities.CRMCaseCategory>
{
    public IList<CRMCaseServiceRequestCategoryMapDto> CRMCaseServiceRequestCategoryMaps { get; set; } = new List<CRMCaseServiceRequestCategoryMapDto>();
    public IList<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>();
}
public class CRMCaseAssignedToTeamDto
{
    public Guid CRMCaseId { get; set; }
    public Guid CRMTeamId { get; set; }

    [JsonIgnore]
    public CRMCaseDto CRMCase { get; set; } = null!;
    public CRMTeamDto CRMTeam { get; set; } = null!;
}
public class CRMCaseAssignedToUserDto
{
    public Guid CRMCaseId { get; set; }
    public Guid PersonId { get; set; }

    [JsonIgnore]
    public CRMCaseDto CRMCase { get; set; } = null!;
    public PersonDto Person { get; set; } = null!;
}
public class CRMCaseDocumentDto : BaseDtoType<CRMCaseDocumentDto, Entities.CRMCaseDocument>
{
    public Guid CRMCaseId { get; set; }
    public Guid DocumentId { get; set; }
    public int CRMCaseDocumentStatusId { get; set; }
    public Guid ReferenceNo { get; set; }

    public CRMCaseDto CRMCase { get; set; } = null!;
    public CRMCaseDocumentStatusDto CRMCaseDocumentStatus { get; set; } = null!;
    public DocumentDto Document { get; set; } = null!;
}
public class CRMCaseDocumentStatusDto : BaseDtoReferenceType<CRMCaseDocumentStatusDto, Entities.CRMCaseDocumentStatus>
{
    public List<CRMCaseDocumentDto> CRMCaseDocuments { get; } = new List<CRMCaseDocumentDto>();
}
public class CRMCaseNoteDto : BaseDtoType<CRMCaseNoteDto, Entities.CRMCaseNote>
{
    public Guid CRMCaseId { get; set; }
    public string Description { get; set; } = null!;

    public CRMCaseDto CRMCase { get; set; } = null!;
}
public partial class CRMCasePriorityDto : BaseDtoReferenceType<CRMCasePriorityDto, Entities.CRMCasePriority>
{
    public IList<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>();
}
public partial class CRMCaseProblemReasonDto : BaseDtoReferenceType<CRMCaseProblemReasonDto, Entities.CRMCaseProblemReason>
{
    public IList<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>();
}
public partial class CRMCaseProblemTypeDto : BaseDtoReferenceType<CRMCaseProblemTypeDto, Entities.CRMCaseProblemType>
{
    public IList<CRMCaseDto> CRMCases { get; } = new List<CRMCaseDto>();
}
public partial class CRMCaseRequestTypeDto : BaseDtoReferenceType<CRMCaseRequestTypeDto, Entities.CRMCaseRequestType>
{
    public IList<CRMCaseServiceRequestCategoryMapDto> CRMCaseServiceRequestCategoryMaps { get; set; } = new List<CRMCaseServiceRequestCategoryMapDto>();

    public IList<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>();
}
public partial class CRMCaseResolutionTypeDto : BaseDtoReferenceType<CRMCaseResolutionTypeDto, Entities.CRMCaseResolutionType>
{
    public IList<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>();
}
public partial class CRMCaseServiceRequestCategoryMapDto : BaseDtoReferenceType<CRMCaseServiceRequestCategoryMapDto, Entities.CRMCaseServiceRequestCategoryMap>
{
    public int CRMCaseServiceTypeId { get; set; }

    public int CRMCaseRequestTypeId { get; set; }

    public int? CRMCaseCategoryId { get; set; }

    public CRMCaseCategoryDto? CRMCaseCategory { get; set; }
    public CRMCaseRequestTypeDto CRMCaseRequestType { get; set; } = null!;
    public CRMCaseServiceTypeDto CRMCaseServiceType { get; set; } = null!;
}
public partial class CRMCaseServiceTypeDto : BaseDtoReferenceType<CRMCaseServiceTypeDto, Entities.CRMCaseServiceType>
{
    public IList<CRMCaseServiceRequestCategoryMapDto> CRMCaseServiceRequestCategoryMaps { get; set; } = new List<CRMCaseServiceRequestCategoryMapDto>();
    public IList<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>();
}
public class CRMCaseStatusDto : BaseDtoReferenceType<CRMCaseStatusDto, Entities.CRMCaseStatus>
{
    [JsonIgnore]
    public List<CRMCaseStatusChangeDto> CRMCaseStatusChanges { get; set; } = new List<CRMCaseStatusChangeDto>();
    [JsonIgnore]
    public List<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>();
}
public class CRMCaseStatusChangeDto : BaseDtoType<CRMCaseStatusChangeDto, Entities.CRMCaseStatusChange>
{
    public Guid CRMCaseId { get; set; }
    public int CRMCaseStatusId { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public string? Comment { get; set; }
    public int SortId { get; set; }

    public PersonDto? AssignedToUser { get; set; }

    public CRMCaseDto CRMCase { get; set; } = null!;

    public CRMCaseStatusDto CRMCaseStatus { get; set; } = null!;
}
public class CRMCaseTypeDto : BaseDtoReferenceType<CRMCaseTypeDto, Entities.CRMCaseType>
{
    public List<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>();
}
public partial class CRMCaseWorkflowDto : BaseDtoType<CRMCaseWorkflowDto, Entities.CRMCaseWorkflow>
{
    public Guid WorkflowId { get; set; }
    public int CRMRequestTypeId { get; set; }
    public Guid? CompanyId { get; set; }
    public string StepName { get; set; } = null!;
    public int FromStatusId { get; set; }
    public string Action { get; set; } = null!;
    public int ToStatusId { get; set; }
    public bool RequireApproval { get; set; }

    public WorkflowDto Workflow { get; set; } = null!;
}
public class CRMTeamDto : BaseDtoType<CRMTeamDto, Entities.CRMTeam>
{
    public string? Description { get; set; }

    public IList<CRMCaseAssignedToTeamDto> CRMCaseAssignedToTeams { get; set; } = new List<CRMCaseAssignedToTeamDto>();
    public IList<PersonDto> People { get; set; } = new List<PersonDto>();
}
public class DesignationDto : BaseDtoReferenceType<DesignationDto, Entities.Designation>
{
    public IList<PersonDto> People { get; set; } = new List<PersonDto>();
}
public class DeviceDto : BaseDtoType<DeviceDto, Entities.Device>
{
    public Guid PersonId { get; set; }
    public Guid? WarehouseId { get; set; } = null!;
    public int DeviceStatusId { get; set; }
    public string SerialNo { get; set; } = null!;
    public string Brand { get; set; } = null!;
    public string DeviceName { get; set; } = null!;
    public string DeviceType { get; set; } = null!;
    public string YearClass { get; set; } = null!;
    public string Manufacturer { get; set; } = null!;
    public string ModelName { get; set; } = null!;
    public string BuildId { get; set; } = null!;
    public string OSName { get; set; } = null!;
    public string OSVersion { get; set; } = null!;
    public string IMEI_1 { get; set; } = null!;
    public string IMEI_2 { get; set; } = null!;
    public string StatusDescription { get; set; } = "";
    public string push_token { get; set; } = "";

    [JsonIgnore]
    public WarehouseDto? Warehouse { get; set; } = null!;

    [JsonIgnore]
    public PersonDto Person { get; set; } = new PersonDto { };

    [JsonIgnore]
    public DeviceStatusDto DeviceStatus { get; set; } = new DeviceStatusDto { };
}
public class DeviceStatusDto : BaseDtoReferenceType<DeviceStatusDto, Entities.DeviceStatus>
{
}
public class DistrictDto : BaseDtoReferenceType<DistrictDto, Entities.District>
{
    public string Seat { get; set; } = null!;
    public string MIIFClass { get; set; } = null!;
    public double Area { get; set; }
    public double Population { get; set; }
    public double Density { get; set; }
    public bool IsDistrict { get; set; }
    public string? IsMetro { get; set; }
    public int ProvinceId { get; set; }
    public int? ParentDistrictId { get; set; }
}
public class DocumentDto : BaseDtoType<DocumentDto, Entities.Document>
{
    public int? DocumentCategoryId { get; set; }
    public int DocumentTypeId { get; set; }
    public string Description { get; set; } = null!;
    public string? Comment { get; set; }
    public string FileName { get; set; } = null!;
    public string MimeType { get; set; } = null!;
    public string? HashSignature { get; set; }
    public Guid ReferenceNo { get; set; }
    public Guid EncryptionSalt { get; set; }
    public DateTimeOffset StorageDate { get; set; }
    public string StorageDirectory { get; set; } = null!;
    public string SourcedFrom { get; set; } = null!;
    public Guid UploadedBy { get; set; }

    public IList<CRMCaseDocumentDto> CRMCaseDocuments { get; set; } = new List<CRMCaseDocumentDto>();
    public IList<CompanyDocumentDto> CompanyDocuments { get; set; } = new List<CompanyDocumentDto>();
    public DocumentBarcodeDto? DocumentBarcode { get; set; }
    public DocumentCategoryDto DocumentCategory { get; set; } = null!;
    public DocumentTypeDto DocumentType { get; set; } = null!;
}
public class DocumentBarcodeDto : BaseDtoType<DocumentBarcodeDto, Entities.DocumentBarcode>
{
    public Guid DocumentId { get; set; }
    public Guid BarcodeId { get; set; }

    public BarcodeDto Barcode { get; set; } = null!;
    public DocumentDto Document { get; set; } = null!;
}
public class DocumentCategoryDto : BaseDtoReferenceType<DocumentCategoryDto, Entities.DocumentCategory>
{
    public List<DocumentDto> Documents { get; set; } = new List<DocumentDto>();
}
public class DocumentTypeDto : BaseDtoReferenceType<DocumentTypeDto, Entities.DocumentType>
{
    public List<DocumentDto> Documents { get; set; } = new List<DocumentDto>();
}
public class EventTypeDto : BaseDtoReferenceType<EventTypeDto, Entities.EventType>
{
    public List<WarehouseNotificationDto> WarehouseNotifications { get; set; } = new List<WarehouseNotificationDto>();
}
public class FinancialClassDto : BaseDtoReferenceType<FinancialClassDto, Entities.FinancialClass>
{
    [JsonIgnore]
    public IList<RetailerProfileDto> RetailerProfiles { get; set; } = new List<RetailerProfileDto>();
}
public class GenderDto : BaseDtoReferenceType<GenderDto, Entities.Gender>
{
    [JsonIgnore]
    public IList<PersonDto> People { get; set; } = new List<PersonDto>();
}
public class InventoryDto : BaseDtoType<InventoryDto, Entities.Inventory>
{
    public Guid? ParentId { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid WarehouseLocationId { get; set; }
    public Guid ProductId { get; set; }
    public int UOMId { get; set; }
    public int InventoryStatusId { get; set; }
    public string SerialNumber { get; set; } = null!;
    public DateTimeOffset? DatePurchased { get; set; }
    public string? PONumber { get; set; }
    public string InvoiceNumber { get; set; } = null!;
    public double InvoiceAmount { get; set; }
    public double UnitPrice { get; set; }
    public int QtyOnHand { get; set; }
    public string? Notes { get; set; }
    public int MinStockLevel { get; set; }
    public int MaxStockLevel { get; set; }
    public int ReOrderLevel { get; set; }
    public bool IsDiscontinued { get; set; }

    public InventoryBarcodeDto? InventoryBarcode { get; set; }
    public InventoryStatusDto? InventoryStatus { get; set; }
    public IList<InventoryWarehouseLocationDto> InventoryWarehouseLocations { get; set; } = new List<InventoryWarehouseLocationDto>();
    public IList<InventoryDto> InverseParent { get; set; } = new List<InventoryDto>();
    public InventoryDto? Parent { get; set; }
    public ProductDto? Product { get; set; }
    public IList<StockAdjustmentItemDto> StockAdjustmentItems { get; set; } = new List<StockAdjustmentItemDto>();
    public IList<StockTakeItemDto> StockTakeItems { get; set; } = new List<StockTakeItemDto>();
    public IList<StockTicketItemDto> StockTicketItems { get; set; } = new List<StockTicketItemDto>();
    public IList<StockTransactionDto> StockTransactions { get; set; } = new List<StockTransactionDto>();
    public UOMDto? UOM { get; set; }
    public WarehouseDto? Warehouse { get; set; }
    public WarehouseLocationDto? WarehouseLocation { get; set; }
    public IList<PhotoDto> Photos { get; set; } = new List<PhotoDto>();
}
public class InventoryBarcodeDto : BaseDtoType<InventoryBarcodeDto, Entities.InventoryBarcode>
{
    public Guid InventoryId { get; set; }
    public Guid BarcodeId { get; set; }

    public BarcodeDto Barcode { get; set; } = null!;
    public InventoryDto Inventory { get; set; } = null!;
}
public class InventoryStatusDto : BaseDtoReferenceType<InventoryStatusDto, Entities.InventoryStatus>
{
    public List<InventoryDto> Inventories { get; set; } = new List<InventoryDto>();
}
public class InventoryWarehouseLocationDto : BaseDtoType<InventoryWarehouseLocationDto, Entities.InventoryWarehouseLocation>
{
    public Guid InventoryId { get; set; }
    public Guid WarehouseLocationId { get; set; }
    public int Qty { get; set; }

    public InventoryDto Inventory { get; set; } = null!;
    public WarehouseLocationDto WarehouseLocation { get; set; } = null!;
}
public class JobCardDto : BaseDtoType<JobCardDto, Entities.JobCard>
{
    public Guid CRMCaseId { get; set; }
    public int JobCardTypeId { get; set; }
    public int CurrentStatusId { get; set; }
    public Guid? AssignedToId { get; set; }

    public CRMCaseDto CRMCase { get; set; } = null!;
    public JobCardStatusDto CurrentStatus { get; set; } = null!;
    public IList<JobCardApprovalDto> JobCardApprovals { get; set; } = new List<JobCardApprovalDto>();
    public JobCardCaseDetailDto? JobCardCaseDetail { get; set; }
    public IList<JobCardOperatingTimeDto> JobCardOperatingTimes { get; set; } = new List<JobCardOperatingTimeDto>();
    public IList<JobCardStatusChangeDto> JobCardStatusChanges { get; set; } = new List<JobCardStatusChangeDto>();
    public JobCardTypeDto JobCardType { get; set; } = null!;
    public IList<QuestionnaireResponseDto> QuestionnaireResponses { get; set; } = new List<QuestionnaireResponseDto>();
    public IList<PhotoDto> Photos { get; set; } = new List<PhotoDto>();
    public IList<StockTicketDto> StockTickets { get; set; } = new List<StockTicketDto>();
}
public class JobCardApprovalDto : BaseDtoType<JobCardApprovalDto, Entities.JobCardApproval>
{
    public Guid ApprovalHeaderId { get; set; }
    public Guid ApprovalEvidenceId { get; set; }
    public Guid JobCardId { get; set; }

    public ApprovalEvidenceDto ApprovalEvidence { get; set; } = null!;
    public JobCardApprovalHeaderDto ApprovalHeader { get; set; } = null!;
    public JobCardDto JobCard { get; set; } = null!;
}
public class JobCardApprovalHeaderDto : BaseDtoType<JobCardApprovalHeaderDto, Entities.JobCardApprovalHeader>
{
    public Guid ApprovalHeaderId { get; set; }

    public ApprovalHeaderDto ApprovalHeader { get; set; } = null!;
    public List<JobCardApprovalDto> JobCardApprovals { get; set; } = new List<JobCardApprovalDto>();
}
public class JobCardCaseDetailDto
{
    public Guid JobCardId { get; set; }
    public string? RetailerId { get; set; }
    public string ReferenceNo { get; set; } = null!;
    public string? CustReferenceNo { get; set; }
    public string RouteNumber { get; set; } = null!;
    public string? Description { get; set; }
    public string? ProblemDetail { get; set; }
    public string SalesRegionName { get; set; } = null!;
    public string? TeamName { get; set; }
    public string ProblemShortDescription { get; set; } = null!;
    public int? ProblemTypeId { get; set; }
    public string ProblemDescription { get; set; } = null!;
    public string CompanyName { get; set; } = null!;
    public string ContactName { get; set; } = null!;
    public string ContactNumber { get; set; } = null!;
    public Guid AddressRegionId { get; set; }
    public string AddressLine1 { get; set; } = null!;
    public string AddressLine2 { get; set; } = null!;
    public string AddressLine3 { get; set; } = null!;
    public string? AddressLine4 { get; set; }
    public string? AddressPostalCode { get; set; }
    public string? AddressCity { get; set; }
    public string? GPSCoOrdinates { get; set; }

    public JobCardDto JobCard { get; set; } = null!;
}
public class JobCardOperatingTimeDto
{
    public Guid JobCardId { get; set; }
    public int JobCardStatusId { get; set; }
    public DateTimeOffset RecordedAt { get; set; }
    public string OdometerReading { get; set; } = null!;
    public string GPSCoOrdinates { get; set; } = null!;

    public JobCardDto JobCard { get; set; } = null!;
    public JobCardStatusDto JobCardStatus { get; set; } = null!;
}
public class JobCardStatusDto : BaseDtoReferenceType<JobCardStatusDto, Entities.JobCardStatus>
{
    public List<JobCardOperatingTimeDto> JobCardOperatingTimes { get; set; } = new List<JobCardOperatingTimeDto>();
    public List<JobCardStatusChangeDto> JobCardStatusChanges { get; set; } = new List<JobCardStatusChangeDto>();
    public List<JobCardDto> JobCards { get; set; } = new List<JobCardDto>();
}
public class JobCardStatusChangeDto : BaseDtoReferenceType<JobCardStatusChangeDto, Entities.JobCardStatusChange>
{
    public Guid JobCardId { get; set; }
    public int JobCardStatusId { get; set; }

    public JobCardDto JobCard { get; set; } = null!;
    public JobCardStatusDto JobCardStatus { get; set; } = null!;
}
public class JobCardTypeDto : BaseDtoReferenceType<JobCardTypeDto, Entities.JobCardType>
{
    public List<JobCardDto> JobCards { get; set; } = new List<JobCardDto>();
    public List<QuestionnaireDto> Questionnaires { get; set; } = new List<QuestionnaireDto>();
}
public partial class LanguageDto : BaseDtoReferenceType<LanguageDto, Entities.Language>
{
}
public class ManufacturerDto : BaseDtoType<ManufacturerDto, Entities.Manufacturer>
{
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;

    public IList<ProductDto> Products { get; set; } = new List<ProductDto>();
}
public partial class PaymentMethodDto : BaseDtoReferenceType<PaymentMethodDto, Entities.PaymentMethod>
{
}
public partial class PersonDto : BaseDtoType<PersonDto, Entities.Person>
{    
    public int? UserProfileId { get; set; }
    public int TitleId { get; set; }
    public int GenderId { get; set; }
    public int? DesignationId { get; set; }
    public string FirstName { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public string? OtherName { get; set; } = null!;
    public DateTime? DOB { get; set; }
    public string? IDNumber { get; set; } = null!;
    public string? PassportNumber { get; set; } = null!;
    public string? EmployeeNumber { get; set; } = null!;
    public string Department { get; set; } = null!;
    public Guid? ids_usr_sub { get; set; }

    [JsonIgnore]
    public IList<AddressDto> Addresses { get; } = new List<AddressDto>();
    [JsonIgnore]
    public IList<ApprovalRequiredAuthDto> ApprovalRequiredAuths { get; } = new List<ApprovalRequiredAuthDto>();
    [JsonIgnore]
    public IList<CRMCaseAssignedToUserDto> CRMCaseAssignedToUsers { get; } = new List<CRMCaseAssignedToUserDto>();
    [JsonIgnore]
    public IList<CRMCaseStatusChangeDto> CRMCaseStatusChanges { get; } = new List<CRMCaseStatusChangeDto>();
    [JsonIgnore]
    public IList<CRMCaseDto> CRMCases { get; } = new List<CRMCaseDto>();
    [JsonIgnore]
    public IList<ContactDetailDto> ContactDetails { get; } = new List<ContactDetailDto>();
    [JsonIgnore]
    public IList<CourierDriverDto> CourierDrivers { get; } = new List<CourierDriverDto>();
    [JsonIgnore]
    public virtual DesignationDto? Designation { get; set; }
    [JsonIgnore]
    public IList<DeviceDto> Devices { get; } = new List<DeviceDto>();
    public virtual GenderDto? Gender { get; set; } = null!;
    [JsonIgnore]
    public virtual TitleDto? Title { get; set; } = null!;
    [JsonIgnore]
    public virtual UserProfileDto? UserProfile { get; set; }
    [JsonIgnore]
    public virtual WarehouseDto? Warehouse { get; set; }
    [JsonIgnore]
    public IList<CRMTeamDto> CRMTeams { get; } = new List<CRMTeamDto>();
    [JsonIgnore]
    public IList<CompanyDto> Companies { get; } = new List<CompanyDto>();
    [JsonIgnore]
    public IList<CompanyDto> CompaniesNavigation { get; } = new List<CompanyDto>();
}
public class PhotoDto : BaseDtoType<PhotoDto, Entities.Photo>
{
    public string FileName { get; set; } = null!;
    public string ServerPath { get; set; } = null!;
    public string HashId { get; set; } = null!;
    public string MimeType { get; set; } = null!;

    public List<PhotoTagDto> PhotoTags { get; set; } = new List<PhotoTagDto>();
    public List<BarcodeDto> Barcodes { get; set; } = new List<BarcodeDto>();
    public List<InventoryDto> Inventories { get; set; } = new List<InventoryDto>();
    public List<JobCardDto> JobCards { get; set; } = new List<JobCardDto>();
    public List<ProductDto> Products { get; set; } = new List<ProductDto>();
    public List<StockTicketDto> StockTickets { get; set; } = new List<StockTicketDto>();
}
public class PhotoTagDto : BaseDtoType<PhotoTagDto, Entities.PhotoTag>
{
    public Guid PhotoId { get; set; }
    public string Tag { get; set; } = null!;

    public PhotoDto Photo { get; set; } = null!;
}
public class ProductDto : BaseDtoType<ProductDto, Entities.Product>
{
    public Guid SupplierId { get; set; }
    public int ProductClassId { get; set; }
    public int ProductStatusId { get; set; }
    public int ProductTypeId { get; set; }
    public int ProductCategoryId { get; set; }
    public Guid? ManufacturerId { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public double UnitPrice { get; set; }
    public int CurrencyId { get; set; } = 5!;
    public bool EnforceUniqueness { get; set; }
    public bool IsDiscontinued { get; set; }
    public int? mig_prod_id { get; set; }

    [JsonIgnore]
    public IList<InventoryDto> Inventories { get; set; } = new List<InventoryDto>();
    [JsonIgnore]
    public ManufacturerDto? Manufacturer { get; set; }
    [JsonIgnore]
    public ProductCategoryDto ProductCategory { get; set; } = null!;
    [JsonIgnore]
    public ProductClassDto ProductClass { get; set; } = null!;
    [JsonIgnore]
    public ProductStatusDto ProductStatus { get; set; } = null!;
    [JsonIgnore]
    public ProductTypeDto ProductType { get; set; } = null!;
    [JsonIgnore]
    public SupplierDto Supplier { get; set; } = null!;
    [JsonIgnore]
    public CurrencyDto Currency { get; set; } = null!;
    [JsonIgnore]
    public IList<BarcodeDto> Barcodes { get; set; } = new List<BarcodeDto>();
    [JsonIgnore]
    public IList<PhotoDto> Photos { get; set; } = new List<PhotoDto>();
  
    
}
public class ProductCategoryDto : BaseDtoReferenceType<ProductCategoryDto, Entities.ProductCategory>
{
    public List<ProductDto> Products { get; set; } = new List<ProductDto>();
}
public class ProductClassDto : BaseDtoReferenceType<ProductClassDto, Entities.ProductClass>
{
    public List<ProductDto> Products { get; set; } = new List<ProductDto>();
}
public class ProductStatusDto : BaseDtoReferenceType<ProductStatusDto, Entities.ProductStatus>
{
    public List<ProductDto> Products { get; set; } = new List<ProductDto>();
}
public partial class ProductTypeDto : BaseDtoReferenceType<ProductTypeDto, Entities.ProductType>
{
    public IList<ProductDto> Products { get; set; } = new List<ProductDto>();
}
public class ProvinceDto : BaseDtoReferenceType<ProvinceDto, Entities.Province>
{
    public int CountryId { get; set; }

    [JsonIgnore]
    public IList<AddressDto> Addresses { get; set; } = new List<AddressDto>();
    public CountryDto Country { get; set; } = null!;
    [JsonIgnore]
    public List<RegionDto> Regions { get; set; } = new List<RegionDto>();
    [JsonIgnore]
    public IList<SuburbDto> Suburbs { get; set; } = new List<SuburbDto>();
}
public class PushNotificationDto : BaseDtoType<PushNotificationDto, Entities.PushNotification>
{
    public int EventTypeId { get; set; }
    public int PushNotificationTypeId { get; set; }
    public Guid UserId { get; set; }
    public string MessageTitle { get; set; } = null!;
    public string MessageContent { get; set; } = null!;
    public bool Sent { get; set; }

    public PushNotificationTypeDto PushNotificationType { get; set; } = null!;
}
public class PushNotificationTypeDto : BaseDtoReferenceType<PushNotificationTypeDto, Entities.PushNotificationType>
{
    public List<PushNotificationDto> PushNotifications { get; set; } = new List<PushNotificationDto>();
}
public class QuestionDto : BaseDtoType<QuestionDto, Entities.Question>
{
    public Guid QuestionnaireId { get; set; }
    public int QuestionSectionId { get; set; }
    public string Description { get; set; } = null!;
    public int SortId { get; set; }

    [JsonIgnore]
    public List<QuestionResponseDto> QuestionResponses { get; set; } = new List<QuestionResponseDto>();
    [JsonIgnore]
    public QuestionSectionDto QuestionSection { get; set; } = null!;
    [JsonIgnore]
    public QuestionnaireDto Questionnaire { get; set; } = null!;
}
public class QuestionnaireDto : BaseDtoType<QuestionnaireDto, Entities.Questionnaire>
{
    public int JobCardTypeId { get; set; }
    public string Description { get; set; } = null!;

    [JsonIgnore]
    public JobCardTypeDto? JobCardType { get; set; } = null!;
    [JsonIgnore]
    public List<QuestionSectionDto> QuestionSections { get; set; } = new List<QuestionSectionDto>();
    [JsonIgnore]
    public List<QuestionnaireResponseDto> QuestionnaireResponses { get; set; } = new List<QuestionnaireResponseDto>();
    [JsonIgnore]
    public List<QuestionDto> Questions { get; set; } = new List<QuestionDto>();
}
public class QuestionnaireResponseDto
{
    public Guid QuestionnaireId { get; set; }
    public string Description { get; set; } = null!;
    public Guid OwnedBy { get; set; }
    public DateTimeOffset ExpiryDate { get; set; }

    public List<QuestionResponseDto> QuestionResponses { get; set; } = new List<QuestionResponseDto>();
    public QuestionnaireDto Questionnaire { get; set; } = null!;
    public List<JobCardDto> JobCards { get; } = new List<JobCardDto>();
}
public class QuestionnaireStatusDto : BaseDtoReferenceType<QuestionnaireStatusDto, Entities.QuestionnaireStatus>
{
}
public class QuestionResponseDto : BaseDtoType<QuestionResponseDto, Entities.QuestionResponse>
{
    public Guid QuestionId { get; set; }
    public Guid QuestionnaireResponseId { get; set; }
    public string Description { get; set; } = null!;

    [JsonIgnore]
    public QuestionDto Question { get; set; } = null!;
    [JsonIgnore]
    public QuestionnaireResponseDto QuestionnaireResponse { get; set; } = null!;
}
public class QuestionSectionDto : BaseDtoReferenceType<QuestionSectionDto, Entities.QuestionSection>
{
    public Guid QuestionnaireId { get; set; }

    [JsonIgnore]
    public QuestionnaireDto? Questionnaire { get; set; } = null!;

    [JsonIgnore]
    public List<QuestionDto> Questions { get; } = new List<QuestionDto>();
}
public class RegionDto : BaseDtoType<RegionDto, Entities.Region>
{
    public int CountryId { get; set; }
    public int ProvinceId { get; set; }
    public string? SubDistrict { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string? MagisterialDistrict { get; set; }
    public string? PostalCode { get; set; }
    public int? mig_mag_district_id { get; set; }
    public int? mig_district_id { get; set; }
    public int SortId { get; set; }

    [JsonIgnore]
    public IList<CompanyDto> Companies { get; set; } = new List<CompanyDto>();
    public CountryDto Country { get; set; } = null!;
    public ProvinceDto Province { get; set; } = null!;
    public IList<WarehouseDto> Warehouses { get; set; } = new List<WarehouseDto>();
    public IList<SuburbDto> Suburbs { get; set; } = new List<SuburbDto>();
}
public class RetailerNoteDto : BaseDtoType<RetailerNoteDto, Entities.RetailerNote>
{
    public Guid RetailerId { get; set; }
    public string Description { get; set; } = null!;

    [JsonIgnore]
    public RetailerProfileDto Retailer { get; set; } = null!;
}
public partial class RetailerProfileDto : BaseDtoType<RetailerProfileDto, Entities.RetailerProfile>
{
    public Guid CompanyId { get; set; }

    public int RetailerStatusId { get; set; }

    public int RetailerTypeId { get; set; }

    public string RetailerId { get; set; } = null!;

    public string? ReportToRetailerId { get; set; }

    public string? BillToRetailerId { get; set; }

    public string Code { get; set; } = null!;

    public int OnlineTypeId { get; set; }

    public string? ESConnectId { get; set; }

    public string OnlinePriv { get; set; } = null!;

    public int? ITCRiskTypeId { get; set; }

    public double? ITCRiskScore { get; set; }

    public string DepositAmount { get; set; } = null!;

    public DateTime? DepositPaid { get; set; }

    public string? DDRID { get; set; }

    public int? RouteNumber { get; set; }

    public bool IsAutoCash { get; set; }

    public DateTimeOffset? ContractExpiryDate { get; set; }

    public string CommissionClass { get; set; } = null!;

    public int CashingTypeId { get; set; }

    public int? StoreTypeId { get; set; }

    public string? StoreType { get; set; }

    public string? B2BChannelId { get; set; }

    public string? ApprovedBy { get; set; }

    public string MagisterialDistrict { get; set; } = null!;

    public string? SalesClass { get; set; }

    public int? ParticipateCodeOfPract { get; set; }

    public string? APPC { get; set; }

    public int? PaymentTypeId { get; set; }

    public int? FinancialClassId { get; set; }

    public int? PlayStationG1 { get; set; }

    public int? PlayStationG2 { get; set; }

    public int? BetslipHolder { get; set; }

    public int? EaziwinBetslipHolder1 { get; set; }

    public int? EaziwinBetslipHolder2 { get; set; }

    public int? EaziwinBetslipHolder3 { get; set; }

    public int? PavementFlags { get; set; }

    public int? PavementFlagsBase { get; set; }

    public int? TelescopicFlags { get; set; }

    public int? WallMount { get; set; }

    public int? JackpotSignAndSleeve { get; set; }

    public int? AFramePavementSigns { get; set; }

    public int? RetailerManual { get; set; }

    public int? A3Frame { get; set; }

    public int? GidaniSidewalkFlag { get; set; }

    public int? GidaniPlaystation { get; set; }

    public int? GidaniJackpotSign { get; set; }

    public int? GidaniWallmountSign { get; set; }

    public int? AgeComplianceSticker { get; set; }

    public string? mig_b2b_alias { get; set; }

    public string? mig_store_typ { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    //[JsonIgnore]
    //public ITCRiskTypeDto? ITCRiskType { get; set; } = null!;

    //[JsonIgnore]
    //public CashingTypeDto? CashingType { get; set; } = null!;

    //[JsonIgnore]
    //public OnlineTypeDto? OnlineType { get; set; } = null!;
    [JsonIgnore]
    public CompanyDto? Company { get; set; } = null!;
    //public FinancialClassDto? FinancialClass { get; set; }
    //public IList<RetailerNoteDto> RetailerNotes { get; set; } = new List<RetailerNoteDto>();
    //public RetailerStatusDto? RetailerStatus { get; set; } = null!;
    //public IList<RetailerTellerDto> RetailerTellers { get; set; } = new List<RetailerTellerDto>();
    //public IList<RetailerTerminalDto> RetailerTerminals { get; set; } = new List<RetailerTerminalDto>();
    //public RetailerTypeDto? RetailerType { get; set; } = null!;
    //public StoreTypeDto? StoreTypeNavigation { get; set; }
}
public class RetailerStatusDto : BaseDtoReferenceType<RetailerStatusDto, Entities.RetailerStatus>
{
    [JsonIgnore]
    public List<RetailerProfileDto> Retailers { get; set; } = new List<RetailerProfileDto>();
}
public class RetailerTellerDto : BaseDtoType<RetailerTellerDto, Entities.RetailerTeller>
{
    public Guid CompanyId { get; set; }
    public string TellerNumber { get; set; } = null!;
    public string TellerType { get; set; } = null!;
    public string TemplateName { get; set; } = null!;
    public string DefaultLangCode { get; set; } = null!;
    public string FinancialClass { get; set; } = null!;
    public bool IsSST { get; set; }

    [JsonIgnore]
    public RetailerProfileDto? RetailerProfile { get; set; }
}
public class RetailerTerminalDto : BaseDtoType<RetailerTerminalDto, Entities.RetailerTerminal>
{
    public Guid CompanyId { get; set; }
    public int TerminalTypeId { get; set; }
    public Guid? RetailerTellerId { get; set; }
    public string TerminalNumber { get; set; } = null!;
    public string TemplateName { get; set; } = null!;
    public string FinancialClass { get; set; } = null!;
    public string CommisionClass { get; set; } = null!;
    public DateTimeOffset? ActivationDate { get; set; }

    [JsonIgnore]
    public RetailerProfileDto? RetailerProfile { get; set; }
    [JsonIgnore]
    public TerminalTypeDto? TerminalType { get; set; }
}
public partial class RetailerTypeDto : BaseDtoReferenceType<RetailerTypeDto, Entities.RetailerType>
{
    [JsonIgnore]
    public IList<RetailerProfileDto> RetailerProfiles { get; set; } = new List<RetailerProfileDto>();
}
public partial class RouteDto : BaseDtoReferenceType<RouteDto, Entities.Route>
{
    [JsonIgnore]
    public IList<CompanyDto> Companies { get; set; } = new List<CompanyDto>();
}
public class StockAdjustmentHeaderDto : BaseDtoType<StockAdjustmentHeaderDto, Entities.StockAdjustmentHeader>
{
    public Guid WarehouseId { get; set; }
    public int StockAdjustmentReasonId { get; set; }

    public List<StockAdjustmentItemDto> StockAdjustmentItems { get; set; } = new List<StockAdjustmentItemDto>();
    public StockAdjustmentReasonDto StockAdjustmentReason { get; set; } = null!;
}
public class StockAdjustmentItemDto : BaseDtoType<StockAdjustmentItemDto, Entities.StockAdjustmentItem>
{
    public Guid StockAdjustmentHeaderId { get; set; }
    public Guid InventoryId { get; set; }
    public int Quantity { get; set; }
    public int Movement { get; set; }

    public InventoryDto Inventory { get; set; } = null!;
    public StockAdjustmentHeaderDto StockAdjustmentHeader { get; set; } = null!;
}
public class StockAdjustmentReasonDto : BaseDtoReferenceType<StockAdjustmentReasonDto, Entities.StockAdjustmentReason>
{
    public List<StockAdjustmentHeaderDto> StockAdjustmentHeaders { get; set; } = new List<StockAdjustmentHeaderDto>();
}
public class StockTakeDto : BaseDtoType<StockTakeDto, Entities.StockTake>
{
    public Guid AccountingPeriodId { get; set; }
    public Guid WarehouseId { get; set; }
    public int StockTakeStatusId { get; set; }
    public string Description { get; set; } = null!;

    public AccountingPeriodDto AccountingPeriod { get; set; } = null!;
    public List<StockTakeApprovalDto> StockTakeApprovals { get; set; } = new List<StockTakeApprovalDto>();
    public List<StockTakeItemDto> StockTakeItems { get; set; } = new List<StockTakeItemDto>();
    public StockTakeStatusDto StockTakeStatus { get; set; } = null!;
    public WarehouseDto Warehouse { get; set; } = null!;
}
public class StockTakeApprovalDto : BaseDtoType<StockTakeApprovalDto, Entities.StockTakeApproval>
{
    public Guid ApprovalHeaderId { get; set; }
    public Guid ApprovalEvidenceId { get; set; }
    public Guid StockTakeId { get; set; }

    public ApprovalEvidenceDto ApprovalEvidence { get; set; } = null!;
    public ApprovalHeaderDto ApprovalHeader { get; set; } = null!;
    public StockTakeDto StockTake { get; set; } = null!;
}
public class StockTakeApprovalHeaderDto : BaseDtoType<StockTakeApprovalHeaderDto, Entities.StockTakeApprovalHeader>
{
    public Guid ApprovalHeaderId { get; set; }
    public int StockTicketTypeId { get; set; }
}
public class StockTakeItemDto : BaseDtoType<StockTakeItemDto, Entities.StockTakeItem>
{
    public Guid StockTakeId { get; set; }
    public Guid InventoryId { get; set; }
    public Guid StockLocationId { get; set; }
    public int StockTakeItemStatusId { get; set; }
    public int QtyCounted { get; set; }
    public int ExpectedQty { get; set; }

    public InventoryDto Inventory { get; set; } = null!;
    public StockTakeDto StockTake { get; set; } = null!;
    public StockTakeItemStatusDto StockTakeItemStatus { get; set; } = null!;
}
public class StockTakeItemStatusDto : BaseDtoReferenceType<StockTakeItemStatusDto, Entities.StockTakeItemStatus>
{
    public List<StockTakeItemDto> StockTakeItems { get; set; } = new List<StockTakeItemDto>();
}
public class StockTakeStatusDto : BaseDtoReferenceType<StockTakeStatusDto, Entities.StockTakeStatus>
{
    public List<StockTakeDto> StockTakes { get; set; } = new List<StockTakeDto>();
}
public class StockTicketDto : BaseDtoType<StockTicketDto, Entities.StockTicket>
{
    public int StockTicketTypeId { get; set; }
    public int StockTicketStatusId { get; set; }
    public string Description { get; set; } = null!;
    public string TrackingNo { get; set; } = null!;
    public string TicketNo { get; set; } = null!;
    public string HashId { get; set; } = null!;
    public Guid FromWarehouseId { get; set; }
    public Guid ToWarehouseId { get; set; }
    public string Notes { get; set; } = null!;
    public Guid? ParentId { get; set; }

    [JsonIgnore]
    public WarehouseDto? FromWarehouse { get; set; } = null!;
    [JsonIgnore]
    public WarehouseDto? ToWarehouse { get; set; } = null!;
    [JsonIgnore]
    public List<StockTicketApprovalDto> StockTicketApprovals { get; set; } = new List<StockTicketApprovalDto>();
    [JsonIgnore]
    public List<StockTicketItemDto> StockTicketItems { get; set; } = new List<StockTicketItemDto>();
    [JsonIgnore]
    public StockTicketStatusDto? StockTicketStatus { get; set; } = null!;
    [JsonIgnore]
    public List<StockTicketStatusChangeDto> StockTicketStatusChanges { get; set; } = new List<StockTicketStatusChangeDto>();
    [JsonIgnore]
    public StockTicketTypeDto? StockTicketType { get; set; } = null!;
    [JsonIgnore]
    public List<StockTransactionDto> StockTransactions { get; set; } = new List<StockTransactionDto>();
    [JsonIgnore]
    public List<JobCardDto> JobCards { get; set; } = new List<JobCardDto>();
    [JsonIgnore]
    public List<PhotoDto> Photos { get; set; } = new List<PhotoDto>();
}
public class StockTicketApprovalDto : BaseDtoType<StockTicketApprovalDto, Entities.StockTicketApproval>
{
    public Guid ApprovalHeaderId { get; set; }
    public Guid ApprovalEvidenceId { get; set; }
    public Guid StockTicketId { get; set; }

    public ApprovalEvidenceDto ApprovalEvidence { get; set; } = null!;
    public StockTicketApprovalHeaderDto ApprovalHeader { get; set; } = null!;
    public StockTicketDto StockTicket { get; set; } = null!;
}
public class StockTicketApprovalHeaderDto : BaseDtoType<StockTicketApprovalHeaderDto, Entities.StockTicketApprovalHeader>
{
    public Guid ApprovalHeaderId { get; set; }
    public int StockTicketTypeId { get; set; }

    public ApprovalHeaderDto ApprovalHeader { get; set; } = null!;
    public List<StockTicketApprovalDto> StockTicketApprovals { get; set; } = new List<StockTicketApprovalDto>();
    public StockTicketTypeDto StockTicketType { get; set; } = null!;
}
public class StockTicketItemDto : BaseDtoType<StockTicketItemDto, Entities.StockTicketItem>
{
    public Guid StockTicketId { get; set; }
    public int StockTicketItemStatusId { get; set; }
    public Guid ProductId { get; set; }
    public Guid InventoryId { get; set; }
    public int Quantity { get; set; }
    public string Notes { get; set; } = null!;

    [JsonIgnore]
    public InventoryDto? Inventory { get; set; }
    [JsonIgnore]
    public ProductDto Product { get; set; } = null!;
    [JsonIgnore]
    public StockTicketDto StockTicket { get; set; } = null!;
}
public class StockTicketItemStatusDto : BaseDtoReferenceType<StockTicketItemStatusDto, Entities.StockTicketItemStatus>
{
    public int StockTicketTypeId { get; set; }

    public List<StockTicketItemDto> StockTicketItems { get; set; } = new List<StockTicketItemDto>();
}
public class StockTicketStatusDto : BaseDtoReferenceType<StockTicketStatusDto, Entities.StockTicketStatus>
{
    public IList<StockTicketStatusChangeDto> StockTicketStatusChanges { get; set; } = new List<StockTicketStatusChangeDto>();
    public IList<StockTicketWorkflowDto> StockTicketWorkflowFromStatuses { get; set; } = new List<StockTicketWorkflowDto>();
    public IList<StockTicketWorkflowDto> StockTicketWorkflowToStatuses { get; set; } = new List<StockTicketWorkflowDto>();
    public IList<StockTicketDto> StockTickets { get; set; } = new List<StockTicketDto>();
}
public class StockTicketStatusChangeDto : BaseDtoReferenceType<StockTicketStatusChangeDto, Entities.StockTicketStatusChange>
{
    public bool IsDeleted { get; set; }
    public Guid StockTicketId { get; set; }
    public int StockTicketStatusId { get; set; }

    public StockTicketDto StockTicket { get; set; } = null!;
    public StockTicketStatusDto StockTicketStatus { get; set; } = null!;
}
public class StockTicketTypeDto : BaseDtoReferenceType<StockTicketTypeDto, Entities.StockTicketType>
{
    public List<StockTicketApprovalHeaderDto> StockTicketApprovalHeaders { get; set; } = new List<StockTicketApprovalHeaderDto>();
    public List<StockTicketWorkflowDto> StockTicketWorkflows { get; set; } = new List<StockTicketWorkflowDto>();
    public List<StockTicketDto> StockTickets { get; set; } = new List<StockTicketDto>();
}
public class StockTicketWorkflowDto : BaseDtoType<StockTicketWorkflowDto, Entities.StockTicketWorkflow>
{
    public Guid WorkflowId { get; set; }
    public int? WarehouseTypeID { get; set; }
    public string ProcessTypeCode { get; set; } = null!;
    public string TypicalRoleType { get; set; } = null!;
    public int NoteTypeId { get; set; }
    public int? FromStatusId { get; set; }
    public int? StockTicketWorkflowActionId { get; set; }
    public int? ToStatusId { get; set; }
    public bool RequireApproval { get; set; }
    public bool WriteTransaction { get; set; }
    public string ExtendedActionTypeHandler { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int SortId { get; set; }

    public StockTicketStatusDto? FromStatus { get; set; }
    public StockTicketTypeDto NoteType { get; set; } = null!;
    public StockTicketWorkflowActionDto? StockTicketWorkflowAction { get; set; }
    public StockTicketStatusDto? ToStatus { get; set; }
    public WarehouseTypeDto? WarehouseType { get; set; }
    public WorkflowDto Workflow { get; set; } = null!;
}
public partial class StockTicketWorkflowActionDto : BaseDtoReferenceType<StockTicketWorkflowActionDto, Entities.StockTicketWorkflowAction>
{
    public IList<StockTicketWorkflowDto> StockTicketWorkflows { get; set; } = new List<StockTicketWorkflowDto>();
}
public class StockTransactionDto : BaseDtoType<StockTransactionDto, Entities.StockTransaction>
{
    public Guid StockTicketId { get; set; }
    public Guid WareHouseId { get; set; }
    public Guid InventoryId { get; set; }
    public int Quantity { get; set; }
    public int Movement { get; set; }

    public InventoryDto Inventory { get; set; } = null!;
    public StockTicketDto StockTicket { get; set; } = null!;
    public WarehouseDto WareHouse { get; set; } = null!;
}
public partial class StoreTypeDto : BaseDtoReferenceType<StoreTypeDto, Entities.StoreType>
{
    [JsonIgnore]
    public IList<RetailerProfileDto> RetailerProfiles { get; set; } = new List<RetailerProfileDto>();
}
public partial class SuburbDto : BaseDtoReferenceType<SuburbDto, Entities.Suburb>
{
    public int ProvinceId { get; set; }
    public string CultureInfo { get; set; } = null!;

    public ProvinceDto Province { get; set; } = null!;
    public IList<RegionDto> Regions { get; } = new List<RegionDto>();
}
public class SupplierDto : BaseDtoType<SupplierDto, Entities.Supplier>
{
    public Guid CompanyId { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;

    [JsonIgnore]
    public CompanyDto Company { get; set; } = null!;
    public IList<ProductDto> Products { get; set; } = new List<ProductDto>();
}
public partial class TbldberrorLogDto
{
    public int DbErrorId { get; set; }

    public int DbErrorNumber { get; set; }

    public string? DbErrorMsg { get; set; }

    public DateTime DbErrorDate { get; set; }

    public string? DbErrorLocation { get; set; }
}
public partial class TerminalTypeDto : BaseDtoReferenceType<TerminalTypeDto, Entities.TerminalType>
{
    [JsonIgnore]
    public IList<RetailerTerminalDto> RetailerTerminals { get; set; } = new List<RetailerTerminalDto>();
}
public partial class TitleDto : BaseDtoReferenceType<TitleDto, Entities.Title>
{
    [JsonIgnore]
    public IList<PersonDto> People { get; set; } = new List<PersonDto>();
}
public class UOMDto : BaseDtoReferenceType<UOMDto, Entities.UOM>
{
    public int? UOMCategoryId { get; set; }
    public List<InventoryDto> Inventories { get; set; } = new List<InventoryDto>();
    public UOMCategoryDto UOMCategory { get; set; } = null!;
}
public partial class UOMCategoryDto : BaseDtoReferenceType<UOMCategoryDto, Entities.UOMCategory>
{
    public IList<UOMDto> UOMs { get; set; } = new List<UOMDto>();
}
public partial class UserProfileDto : BaseDtoReferenceType<UserProfileDto, Entities.UserProfile>
{
    [JsonIgnore]
    public IList<PersonDto> People { get; set; } = new List<PersonDto>();
}
public class WarehouseDto : BaseDtoType<WarehouseDto, Entities.Warehouse>
{
    public Guid? CompanyId { get; set; }
    public Guid? PersonId { get; set; }
    public Guid? ManagerId { get; set; }
    public Guid RegionId { get; set; }
    public int WarehouseTypeId { get; set; }
    public Guid? ParentWarehouseId { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string GPSLocation { get; set; } = null!;
    public string? Notes { get; set; }
    public int SageEvoTypeId { get; set; }
    public bool CanReceivePR { get; set; }
    public bool CanReceive { get; set; }
    public bool CanDispatch { get; set; }
    public bool AllowBuyInto { get; set; }
    public bool AllowSellFrom { get; set; }
    public bool AllowNegativeStock { get; set; }
    public bool AllowBinLocations { get; set; }

    
    [JsonIgnore]
    public virtual ICollection<ApprovalHeader> ApprovalHeaders { get; } = new List<ApprovalHeader>();
    [JsonIgnore]
    public virtual Company? Company { get; set; }
    [JsonIgnore]
    public virtual ICollection<CourierDriver> CourierDrivers { get; } = new List<CourierDriver>();
    [JsonIgnore]
    public virtual ICollection<Inventory> Inventories { get; } = new List<Inventory>();
    [JsonIgnore]
    public virtual ICollection<Warehouse> InverseParentWarehouse { get; } = new List<Warehouse>();
    [JsonIgnore]
    public virtual Warehouse? ParentWarehouse { get; set; }
    [JsonIgnore]
    public virtual Person? Person { get; set; }

    [JsonIgnore]
    public virtual Person? Manager { get; set; }

    [JsonIgnore]
    public virtual Region? Region { get; set; }
    [JsonIgnore]
    public virtual ICollection<StockTake> StockTakes { get; } = new List<StockTake>();
    [JsonIgnore]
    public virtual ICollection<StockTicket> StockTicketFromWarehouses { get; } = new List<StockTicket>();
    [JsonIgnore]
    public virtual ICollection<StockTicket> StockTicketToWarehouses { get; } = new List<StockTicket>();
    [JsonIgnore]
    public virtual ICollection<StockTransaction> StockTransactions { get; } = new List<StockTransaction>();
    [JsonIgnore]
    public virtual ICollection<WarehouseBarcode> WarehouseBarcodes { get; } = new List<WarehouseBarcode>();
    [JsonIgnore]
    public virtual ICollection<WarehouseCertificate> WarehouseCertificates { get; } = new List<WarehouseCertificate>();
    [JsonIgnore]
    public virtual ICollection<WarehouseLocation> WarehouseLocations { get; } = new List<WarehouseLocation>();
    [JsonIgnore]
    public virtual ICollection<Device> Devices { get; set; } = new List<Device>();
    [JsonIgnore]
    public virtual WarehouseType? WarehouseType { get; set; } = null!;
}
public class WarehouseBarcodeDto : BaseDtoType<WarehouseBarcodeDto, Entities.WarehouseBarcode>
{
    public Guid WarehouseId { get; set; }
    public Guid BarcodeId { get; set; }
    public Guid ReferenceNo { get; set; }

    public BarcodeDto Barcode { get; set; } = null!;
    public WarehouseDto Warehouse { get; set; } = null!;
}
public class WarehouseCertificateDto : BaseDtoType<WarehouseCertificateDto, Entities.WarehouseCertificate>
{
    public Guid WarehouseId { get; set; }
    public byte[] CertContent { get; set; } = Array.Empty<byte>();
    public string FriendlyName { get; set; } = null!;
    public string Thumbprint { get; set; } = null!;
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }

    public WarehouseDto Warehouse { get; set; } = null!;
}
public class WarehouseLocationDto : BaseDtoType<WarehouseLocationDto, Entities.WarehouseLocation>
{
    public Guid WarehouseId { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Store { get; set; } = null!;
    public string BinNumber { get; set; } = null!;

    public List<InventoryDto> Inventories { get; set; } = new List<InventoryDto>();
    public IList<InventoryWarehouseLocationDto> InventoryWarehouseLocations { get; set; } = new List<InventoryWarehouseLocationDto>();
    public WarehouseDto Warehouse { get; set; } = null!;
    public WarehouseLocationBarcodeDto? WarehouseLocationBarcode { get; set; }
}
public class WarehouseLocationBarcodeDto : BaseDtoType<WarehouseLocationBarcodeDto, Entities.WarehouseLocationBarcode>
{
    public Guid WarehouseLocationId { get; set; }
    public Guid BarcodeId { get; set; }

    public BarcodeDto Barcode { get; set; } = null!;
    public WarehouseLocationDto WarehouseLocation { get; set; } = null!;
}
public class WarehouseNotificationDto : BaseDtoType<WarehouseNotificationDto, Entities.WarehouseNotification>
{
    public int EventTypeId { get; set; }

    public EventTypeDto EventType { get; set; } = null!;
}
public class WarehouseTypeDto : BaseDtoReferenceType<WarehouseTypeDto, Entities.WarehouseType>
{
    public bool IsOperational { get; set; }

    public IList<StockTicketWorkflowDto> StockTicketWorkflows { get; set; } = new List<StockTicketWorkflowDto>();
    public List<WarehouseDto> Warehouses { get; set; } = new List<WarehouseDto>();
}
public class WorkflowDto : BaseDtoType<WorkflowDto, Entities.Workflow>
{
    public int WorkflowTypeId { get; set; }

    public IList<StockTicketWorkflowDto> StockTicketWorkflows { get; set; } = new List<StockTicketWorkflowDto>();
    public IList<CRMCaseWorkflowDto> CRMCaseWorkflow { get; set; } = new List<CRMCaseWorkflowDto>();
    public WorkflowTypeDto WorkflowType { get; set; } = null!;
}
public class WorkflowTypeDto : BaseDtoReferenceType<WorkflowTypeDto, Entities.WorkflowType>
{
    public List<WorkflowDto> Workflows { get; set; } = new List<WorkflowDto>();
}

public class CurrencyDto : BaseDtoReferenceType<CurrencyDto, Entities.Currency>
{
    public List<CurrencyDto> Currencies { get; set; } = new List<CurrencyDto>();
}