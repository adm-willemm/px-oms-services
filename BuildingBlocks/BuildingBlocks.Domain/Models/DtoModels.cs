using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Enums;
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
    public string? Line2 { get; set; }
    public string? Line3 { get; set; }
    public string? Line4 { get; set; }
    public string PostalCode { get; set; } = null!;
    public string? City { get; set; }
    public int? ProvinceId { get; set; }
    public string? GPSCoOrdinates { get; set; }
    public int? SalesAreaId { get; set; }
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

    [JsonIgnore]
    public SalesArea? SalesArea { get; set; }
}
public class AddressTypeDto : BaseDtoReferenceType<AddressTypeDto, Entities.AddressType>
{
    [JsonIgnore]
    public List<AddressDto> CompanyAddresses { get; set; } = new List<AddressDto>();
}
public class ApprovalDto : BaseDtoType<ApprovalDto, Entities.Approval>
{
    public int WorkflowTypeId { get; set; }
    public int ApprovalTypeId { get; set; }
    public string Description { get; set; } = null!;

    public IList<ApprovalConfigDto> ApprovalConfigs { get; } = new List<ApprovalConfigDto>();
    public IList<ApprovalPersonDto> ApprovalPeople { get; } = new List<ApprovalPersonDto>();
    public ApprovalTypeDto ApprovalType { get; set; } = null!;
    public IList<CompanyApprovalHeaderDto> CompanyApprovalHeaders { get; } = new List<CompanyApprovalHeaderDto>();
    public IList<StockTicketApprovalHeaderDto> StockTicketApprovalHeaders { get; } = new List<StockTicketApprovalHeaderDto>();
    public WorkflowTypeDto WorkflowType { get; set; } = null!;
}
public class ApprovalConfigDto : BaseDtoType<ApprovalConfigDto, Entities.ApprovalConfig>
{
    public Guid ApprovalId { get; set; }
}
public class ApprovalEvidenceStatusDto : BaseDtoReferenceType<ApprovalEvidenceStatusDto, Entities.ApprovalEvidenceStatus>
{
}
public class ApprovalPersonDto : BaseDtoType<ApprovalPersonDto, Entities.ApprovalPerson>
{
    public Guid ApprovalId { get; set; }
    public Guid PersonId { get; set; }
    public Guid WarehouseID { get; set; }
    public int Weight { get; set; } = 0;

    public ApprovalDto Approval { get; set; } = null!;
    public PersonDto Person { get; set; } = null!;
    public WarehouseDto Warehouse { get; set; } = null!;
}
public class ApprovalTypeDto : BaseDtoReferenceType<ApprovalTypeDto, Entities.ApprovalType>
{
}
public class BankDto : BaseDtoReferenceType<BankDto, Entities.Bank>
{
    [JsonIgnore]
    public IList<CompanyBankDetailDto> CompanyBankDetails { get; set; } = new List<CompanyBankDetailDto>();
}
public class BankAccountTypeDto : BaseDtoReferenceType<BankAccountTypeDto, Entities.BankAccountType>
{
    [JsonIgnore]
    public IList<CompanyBankDetailDto> CompanyBankDetails { get; set; } = new List<CompanyBankDetailDto>();
}
public class BankBranchDto : BaseDtoReferenceType<BankBranchDto, Entities.BankBranch>
{
    public int Id { get; set; }

    public int BankId { get; set; }
    public bool IsDefault { get; set; }

    [JsonIgnore]
    public BankDto? Bank { get; set; }
    [JsonIgnore]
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
    public int? ContextId { get; set; } = 0;
    public int? CompanyStatusId { get; set; } = (int)CompanyStatusEnum.InActive;
    public int? CompanyTypeId { get; set; }
    public string? CKRegNo { get; set; }
    public string? Code { get; set; }
    public string CompanyName { get; set; } = null!;
    public string? TradingAs { get; set; }
    public Guid? RegionId { get; set; }
    public Guid? SalesPersonId { get; set; }
    public int? RouteId { get; set; }
    public string? RefCompanyId { get; set; }
    public int? BusinessCategoryId { get; set; }
    public bool IsVatRegistered { get; set; }
    public string? VatRegNumber { get; set; }
    public string? TaxName { get; set; }
    public string? MerchantId { get; set; }
    public string? HeadOfficeCompId { get; set; }
    public string? SequenceNumber { get; set; }
    public string? LibraryDir { get; set; }
    public int? WHTClassId { get; set; }
    public DateTimeOffset? WHTFromDate { get; set; }
    public DateTimeOffset? WHTToDate { get; set; }
    public double? WHTSalesAmount { get; set; }
    public double? WHTValidationAmount { get; set; }
    public bool BBBEECertificate { get; set; }
    public bool BBBEEAffidavit { get; set; }
    public int? BBBEECertificateLevel { get; set; }
    public int? BBBEEAffidavitLevel { get; set; }
    public DateTimeOffset? BBBEECertificateDate { get; set; }
    public DateTimeOffset? BBBEECertificateExpiryDate { get; set; }
    public DateTimeOffset? BBBEEAffidavitDate { get; set; }
    public DateTimeOffset? BBBEEAffidavitExpiryDate { get; set; }
    public bool IsExported { get; set; }

    public int? VATTypeId { get; set; }
    public int? GroupOptionId { get; set; }

    public int? KeyAccountOptionId { get; set; }
    public string? TINNumber { get; set; }    

    [JsonIgnore]
    public BusinessCategoryDto? BusinessCategory { get; set; }
    [JsonIgnore]
    public IList<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>();
    [JsonIgnore]
    public IList<CompanyApprovalHeaderDto> CompanyApprovalHeaders { get; } = new List<CompanyApprovalHeaderDto>();
    [JsonIgnore]
    public IList<AddressDto> Addresses { get; set; } = new List<AddressDto>();
    [JsonIgnore]
    public IList<CompanyBankDetailDto> CompanyBankDetails { get; set; } = new List<CompanyBankDetailDto>();
    //[JsonIgnore]
    //public IList<CompanyContactPersonDto> CompanyContactPeople { get; set; } = new List<CompanyContactPersonDto>();
    [JsonIgnore]
    public IList<CompanyDocumentDto> CompanyDocuments { get; set; } = new List<CompanyDocumentDto>();
    [JsonIgnore]
    public CompanyStatusDto? CompanyStatus { get; set; }
    [JsonIgnore]
    public IList<CompanyStatusChangeDto> CompanyStatusChanges { get; } = new List<CompanyStatusChangeDto>();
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
    public IList<PersonDto> CompanyPersons { get; } = new List<PersonDto>();
    [JsonIgnore]
    public IList<PersonDto> PersonCompanyAccess { get; } = new List<PersonDto>();
    [JsonIgnore]
    public IList<VehicleRepairDto> VehicleRepairs { get; set;} = new List<VehicleRepairDto>();
    [JsonIgnore]
    public VATTypeDto? VATType { get; set; }

    [JsonIgnore]
    public GroupOptionDto? GroupOption { get; set; }

    [JsonIgnore]
    public KeyAccountOptionDto? KeyAccountOption { get; set; }

    [JsonIgnore]
    public IList<VehicleFuelDto> VehicleFuels { get; set; } = new List<VehicleFuelDto>();

    [JsonIgnore]
    public IList<VehicleDto> Vehicles { get; set; } = new List<VehicleDto>();
}
public class CompanyApprovalEvidenceDto : BaseDtoType<CompanyApprovalEvidenceDto, Entities.CompanyApprovalEvidence>
{
    public Guid CompanyApprovalHeaderId { get; set; }
    public string ActionRequestUrl { get; set; } = null!;
    public Guid PersonId { get; set; }
    public string Note { get; set; } = null!;
    public int ApprovalEvidenceStatusId { get; set; }

    [JsonIgnore]
    public IList<CompanyApprovalEvidenceStatusChangeDto> CompanyApprovalEvidenceStatusChanges { get; } = new List<CompanyApprovalEvidenceStatusChangeDto>();
    [JsonIgnore]
    public ApprovalEvidenceStatusDto ApprovalEvidenceStatus { get; set; } = null!;
    [JsonIgnore]
    public CompanyApprovalHeaderDto CompanyApprovalHeader { get; set; } = null!;
    [JsonIgnore]
    public PersonDto Person { get; set; } = null!;
}
public class CompanyApprovalEvidenceStatusChangeDto : BaseDtoReferenceType<CompanyApprovalEvidenceStatusChangeDto, Entities.CompanyApprovalEvidenceStatusChange>
{
    public Guid CompanyApprovalEvidenceId { get; set; }
    public int ApprovalEvidenceStatusId { get; set; }
    public string Note { get; set; } = null!;
    public bool IsDeleted { get; set; }

    [JsonIgnore]
    public ApprovalEvidenceStatusDto ApprovalEvidenceStatus { get; set; } = null!;
    [JsonIgnore]
    public CompanyApprovalEvidenceDto CompanyApprovalEvidence { get; set; } = null!;
}
public class CompanyApprovalHeaderDto : BaseDtoType<CompanyApprovalHeaderDto, Entities.CompanyApprovalHeader>
{
    public Guid CompanyApprovalHeaderId { get; set; }
    public Guid ApprovalId { get; set; }
    public Guid CompanyId { get; set; }

    [JsonIgnore]
    public ApprovalDto Approval { get; set; } = null!;
    [JsonIgnore]
    public CompanyDto Company { get; set; } = null!;
    [JsonIgnore]
    public IList<CompanyApprovalEvidenceDto> CompanyApprovalEvidences { get; } = new List<CompanyApprovalEvidenceDto>();
}
public class CompanyBankDetailDto : BaseDtoType<CompanyBankDetailDto, Entities.CompanyBankDetail>
{

    public Guid CompanyId { get; set; }    

    public int BankId { get; set; }

    public int BankBranchId { get; set; }

    public int BankAccountTypeId { get; set; }

    public string AccountNo { get; set; } = null!;

    public bool IsVerified { get; set; }
}
public class CompanyDeltaSynchDto : BaseDtoType<CompanyDeltaSynchDto, Entities.CompanyDeltaSynch>
{
    public Guid CompanyId { get; set; }
    public DateTime SynchDate { get; set; }
    public bool IsComplete { get; set; }
}
public class CompanyDocumentDto : BaseDtoType<CompanyDocumentDto, Entities.CompanyDocument>
{
    public Guid CompanyId { get; set; }
    public Guid DocumentId { get; set; }
    public Guid ReferenceNo { get; set; }

    [JsonIgnore]
    public CompanyDto Company { get; set; } = null!;
    public DocumentDto Document { get; set; } = null!;
}
public class CompanyStatusDto : BaseDtoReferenceType<CompanyStatusDto, Entities.CompanyStatus>
{
    public Guid CompanyId { get; set; }
    public int CompanyStatusId { get; set; }
    public bool IsDeleted { get; set; }
}
public class CompanyStatusChangeDto : BaseDtoReferenceType<CompanyStatusChangeDto, Entities.CompanyStatusChange>
{
}
public class CompanyTypeDto : BaseDtoReferenceType<CompanyTypeDto, Entities.CompanyType>
{
    [JsonIgnore]
    public IList<CompanyDto> Companies { get; set; } = new List<CompanyDto>();
}
public class CompanyWorkflowDto : BaseDtoType<CompanyWorkflowDto, Entities.CompanyWorkflow>
{
    public Guid WorkflowId { get; set; }
    public string ProcessTypeCode { get; set; } = null!;
    public int? ContextId { get; set; }
    public int? FromStatusId { get; set; }
    public int CompanyWorkflowActionId { get; set; }
    public int ToStatusId { get; set; }
    public bool RequireApproval { get; set; }
    public string ExtendedActionTypeHandler { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int SortId { get; set; }

    //public CompanyWorkflowActionDto CompanyWorkflowAction { get; set; } = null!;
    //public CompanyStatusDto? FromStatus { get; set; }
    //public CompanyStatusDto ToStatus { get; set; } = null!;
    //public WorkflowDto Workflow { get; set; } = null!;
}
public class CompanyWorkflowActionDto : BaseDtoReferenceType<CompanyWorkflowActionDto, Entities.CompanyWorkflowAction>
{
    [JsonIgnore]
    public IList<CompanyWorkflow> CompanyWorkflows { get; } = new List<CompanyWorkflow>();
}
public class OnlineTypeDto : BaseDtoReferenceType<OnlineTypeDto, Entities.OnlineType>
{
    [JsonIgnore]
    public IList<RetailerProfileDto> Retailers { get; set; } = new List<RetailerProfileDto>();
}

public class ITCRiskTypeDto : BaseDtoReferenceType<ITCRiskTypeDto, Entities.ITCRiskType>
{
    [JsonIgnore]
    public IList<RetailerProfileDto> Retailers { get; set; } = new List<RetailerProfileDto>();
}

public class CashingTypeDto : BaseDtoReferenceType<CashingTypeDto, Entities.CashingType>
{
    [JsonIgnore]
    public IList<RetailerProfileDto> Retailers { get; set; } = new List<RetailerProfileDto>();
}
public class CommissionClassDto : BaseDtoReferenceType<CommissionClassDto, Entities.CommissionClass>
{
}
public class BusinessCategoryDto : BaseDtoReferenceType<BusinessCategoryDto, Entities.BusinessCategory>
{
    [JsonIgnore]
    public IList<CompanyDto> Companies { get; set; } = new List<CompanyDto>();
}
public class CacheKeyDto : BaseDtoType<CacheKeyDto, Entities.CacheKey>
{
    public string KeyName { get; set; } = null!;
    public string KeyValue { get; set; } = null!;
}
public partial class CallCycleDto : BaseDtoType<CallCycleDto, Entities.CallCycle>
{
    public int CycleNo { get; set; }
    public string Description { get; set; } = null!;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public bool IsComplete { get; set; }
    public bool IncludeWeekend { get; set; }
}
public partial class CallCycleRouteDto : BaseDtoType<CallCycleRouteDto, Entities.CallCycleRoute>
{
    public Guid CallCycleId { get; set; }
    public DateTime RouteDate { get; set; }
    public int RouteNo { get; set; }
}

public class ContactDetailDto : BaseDtoType<ContactDetailDto, Entities.ContactDetail>
{
    public int ContactDetailTypeId { get; set; }
    public string ContactValue { get; set; } = null!;

    public int? ContactTypeId { get; set; }

    public Guid? PersonId { get; set; }

    public Guid? CompanyId { get; set; }

    [JsonIgnore]
    public ContactDetailTypeDto? ContactDetailType { get; set; }

    [JsonIgnore]
    public ContactTypeDto? ContactType { get; set; }

    [JsonIgnore]
    public Company? Company { get; set; }

    [JsonIgnore]
    public Person? Person { get; set; }

    public bool IsPrimary { get; set; }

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
    public CompanyDto? Company { get; set; } = null!;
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
    public int? CRMCaseStatusId { get; set; }

    public int? CRMCaseTypeId { get; set; }

    public int? CRMCasePriorityId { get; set; }

    public int? CRMCaseServiceTypeId { get; set; }

    public int? CRMCaseRequestTypeId { get; set; }

    public string? CRMCaseRequestTypeOther { get; set; }

    public int? CRMCaseCategoryId { get; set; }

    public int CRMCaseItemId { get; set; }

    public int? CRMCaseProblemTypeId { get; set; }

    public string? CRMCaseProblemTypeOther { get; set; } = null!;

    public int? CRMCaseProblemReasonId { get; set; }

    public string? CRMCaseProblemReasonOther { get; set; } = null!;

    public int? CRMCaseResolutionTypeId { get; set; }

    public string? CRMCaseResolutionTypeOther { get; set; } = null!;
    public int? CRMCaseSourceId { get; set; }

    public int? CRMCaseChannelId { get; set; }

    public int? CRMCaseReporterTypeId { get; set; }

    public Guid? CompanyId { get; set; }

    public Guid? CompanyContactPersonId { get; set; }

    public Guid? CompanyAddressId { get; set; }

    public string ReferenceNo { get; set; } = null!;

    public string? CustReferenceNo { get; set; }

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
    public string? CustomerFullName { get; set; } = null!;

    public string? CustomerContactNumber { get; set; } = null!;

    public string? PlayerFullName { get; set; }

    public string? PlayerMSISDNNo { get; set; }

    public string? ReportedByFullName { get; set; }

    public string? ReportedByContactNumber { get; set; }
    public string? CompanyContactPersonOther { get; set; }
    public Guid? RegionId { get; set; }
    public bool IsResolved { get; set; }
    public bool IsCallCenterCRMCase { get; set; }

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
    public CRMCaseReporterType? CRMCaseReporterType { get; set; } = null!;
    [JsonIgnore]
    public CRMCaseRequestType? CRMCaseRequestType { get; set; } = null!;

    [JsonIgnore]
    public CRMCaseResolutionType? CRMCaseResolutionType { get; set; }
    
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

    [JsonIgnore]
    public RegionDto? Region { get; set; }
}
public class CRMCaseCategoryDto : BaseDtoReferenceType<CRMCaseCategoryDto, Entities.CRMCaseCategory>
{
    public int? ChannelId { get; set; }
    public ICollection<CRMCaseRequestTypeDto> CRMCaseRequestTypes { get; } = new List<CRMCaseRequestTypeDto>();

    [JsonIgnore]
    public CRMCaseChannelDto? Channel { get; set; }
    public IList<CRMCaseServiceRequestCategoryMapDto> CRMCaseServiceRequestCategoryMaps { get; set; } = new List<CRMCaseServiceRequestCategoryMapDto>();
    public IList<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>();
}

public class CRMCaseChannelDto
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public string ViewTemplate { get; set; } = null!;

    public Guid? DefaultCRMTeamId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
    public virtual ICollection<CRMCase> CRMCases { get; } = new List<CRMCase>();

    public virtual ICollection<CRMCaseCategoryDto> CRMCaseCategories { get; } = new List<CRMCaseCategoryDto>();

    public virtual CRMTeam? DefaultCRMTeam { get; set; }
}
public class CRMCaseAssignedToTeamDto
{
    public Guid CRMCaseId { get; set; }
    public Guid CRMTeamId { get; set; }

    [JsonIgnore]
    public CRMCaseDto? CRMCase { get; set; } = null!;
    [JsonIgnore]
    public CRMTeamDto? CRMTeam { get; set; } = null!;
}
public class CRMCaseAssignedToUserDto
{
    public Guid CRMCaseId { get; set; }
    public Guid PersonId { get; set; }

    [JsonIgnore]
    public CRMCaseDto? CRMCase { get; set; } = null!;
    [JsonIgnore]
    public PersonDto? Person { get; set; } = null!;
}
public class CRMCaseDocumentDto : BaseDtoType<CRMCaseDocumentDto, Entities.CRMCaseDocument>
{
    public Guid CRMCaseId { get; set; }
    public Guid DocumentId { get; set; }
    public int CRMCaseDocumentStatusId { get; set; }
    public Guid ReferenceNo { get; set; }

    [JsonIgnore]
    public CRMCaseDto? CRMCase { get; set; } = null!;
    [JsonIgnore]
    public CRMCaseDocumentStatusDto? CRMCaseDocumentStatus { get; set; } = null!;
    [JsonIgnore]
    public DocumentDto? Document { get; set; } = null!;
}
public class CRMCaseDocumentStatusDto : BaseDtoReferenceType<CRMCaseDocumentStatusDto, Entities.CRMCaseDocumentStatus>
{
    public List<CRMCaseDocumentDto> CRMCaseDocuments { get; } = new List<CRMCaseDocumentDto>();
}
public class CRMCaseNoteDto : BaseDtoType<CRMCaseNoteDto, Entities.CRMCaseNote>
{
    public Guid CRMCaseId { get; set; }
    public string Description { get; set; } = null!;

    [JsonIgnore]
    public CRMCaseDto? CRMCase { get; set; } = null!;
}
public class CRMCasePriorityDto : BaseDtoReferenceType<CRMCasePriorityDto, Entities.CRMCasePriority>
{
    public IList<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>();
}
public class CRMCaseProblemReasonDto : BaseDtoReferenceType<CRMCaseProblemReasonDto, Entities.CRMCaseProblemReason>
{
    public IList<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>();
}
public class CRMCaseProblemTypeDto : BaseDtoReferenceType<CRMCaseProblemTypeDto, Entities.CRMCaseProblemType>
{
    [JsonIgnore]
    public IList<CRMCaseDto> CRMCases { get; } = new List<CRMCaseDto>();
}
public class CRMCaseRequestTypeDto : BaseDtoReferenceType<CRMCaseRequestTypeDto, Entities.CRMCaseRequestType>
{
    public int? CaseCategoryId { get; set; }

    public bool CreateJobCard { get; set; }

    public int? JobCardTypeId { get; set; }
    public bool Internal { get; set; } = false;

    [JsonIgnore]
    public CRMCaseCategory? CaseCategory { get; set; }

    [JsonIgnore]
    public JobCardType? JobCardType { get; set; }

    [JsonIgnore]
    public IList<CRMCaseServiceRequestCategoryMapDto> CRMCaseServiceRequestCategoryMaps { get; set; } = new List<CRMCaseServiceRequestCategoryMapDto>();
    [JsonIgnore]
    public IList<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>();
}
public class CRMCaseResolutionTypeDto : BaseDtoReferenceType<CRMCaseResolutionTypeDto, Entities.CRMCaseResolutionType>
{
    [JsonIgnore]
    public IList<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>();
}

public class CRMCaseSourceDto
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

    public virtual ICollection<CRMCase> CRMCases { get; } = new List<CRMCase>();
}
public class CRMCaseServiceRequestCategoryMapDto : BaseDtoReferenceType<CRMCaseServiceRequestCategoryMapDto, Entities.CRMCaseServiceRequestCategoryMap>
{
    public int CRMCaseServiceTypeId { get; set; }

    public int CRMCaseRequestTypeId { get; set; }

    public int? CRMCaseCategoryId { get; set; }

    [JsonIgnore]
    public CRMCaseCategoryDto? CRMCaseCategory { get; set; }
    [JsonIgnore]
    public CRMCaseRequestTypeDto? CRMCaseRequestType { get; set; } = null!;
    [JsonIgnore]
    public CRMCaseServiceTypeDto? CRMCaseServiceType { get; set; } = null!;
}
public class CRMCaseServiceTypeDto : BaseDtoReferenceType<CRMCaseServiceTypeDto, Entities.CRMCaseServiceType>
{
    [JsonIgnore]
    public IList<CRMCaseServiceRequestCategoryMapDto> CRMCaseServiceRequestCategoryMaps { get; set; } = new List<CRMCaseServiceRequestCategoryMapDto>();
    [JsonIgnore]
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

    [JsonIgnore]
    public PersonDto? AssignedToUser { get; set; }
    [JsonIgnore]
    public CRMCaseDto? CRMCase { get; set; } = null!;
    [JsonIgnore]
    public CRMCaseStatusDto? CRMCaseStatus { get; set; } = null!;
}
public class CRMCaseTypeDto : BaseDtoReferenceType<CRMCaseTypeDto, Entities.CRMCaseType>
{
    [JsonIgnore]
    public List<CRMCaseDto> CRMCases { get; set; } = new List<CRMCaseDto>();
}
public class CRMCaseWorkflowDto : BaseDtoType<CRMCaseWorkflowDto, Entities.CRMCaseWorkflow>
{
    public Guid WorkflowId { get; set; }
    public int CRMRequestTypeId { get; set; }
    public Guid? CompanyId { get; set; }
    public string StepName { get; set; } = null!;
    public int FromStatusId { get; set; }
    public string Action { get; set; } = null!;
    public int ToStatusId { get; set; }
    public bool RequireApproval { get; set; }

    [JsonIgnore]
    public WorkflowDto? Workflow { get; set; } = null!;
}
public class CRMTeamDto : BaseDtoType<CRMTeamDto, Entities.CRMTeam>
{
    public string? Description { get; set; }

    public string? Email { get; set; }

    public IList<CRMCaseChannelDto> CRMCaseChannels { get; } = new List<CRMCaseChannelDto>();
    public IList<CRMCaseAssignedToTeamDto> CRMCaseAssignedToTeams { get; set; } = new List<CRMCaseAssignedToTeamDto>();
    public IList<PersonDto> People { get; set; } = new List<PersonDto>();
    public IList<DailyStartEndTimeDto> DaylyStartEndTimes { get; set; } = new List<DailyStartEndTimeDto>();
}
public class DesignationDto : BaseDtoReferenceType<DesignationDto, Entities.Designation>
{
}
public class DeviceDto : BaseDtoType<DeviceDto, Entities.Device>
{
    public Guid PersonId { get; set; }
    public Guid? WarehouseId { get; set; } = null!;
    public int DeviceStatusId { get; set; }
    public string SerialNo { get; set; } = null!;
    public string Brand { get; set; } = null!;
    public string? DeviceName { get; set; } = null!;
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
    public string DeviceId { get; set; } = "";

    [JsonIgnore]
    public WarehouseDto? Warehouse { get; set; } = null!;
    
    [JsonIgnore]
    public PersonDto? Person { get; set; } = new PersonDto { };

    [JsonIgnore]
    public DeviceStatusDto? DeviceStatus { get; set; } = new DeviceStatusDto { };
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
    public bool? IsMetro { get; set; }
    public int ProvinceId { get; set; }
    public int? ParentDistrictId { get; set; }
    [JsonIgnore]
    public virtual ICollection<RetailerProfileDto> RetailerProfiles { get; } = new List<RetailerProfileDto>();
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

    [JsonIgnore]
    public IList<CRMCaseDocumentDto> CRMCaseDocuments { get; set; } = new List<CRMCaseDocumentDto>();
    [JsonIgnore]
    public IList<CompanyDocumentDto> CompanyDocuments { get; set; } = new List<CompanyDocumentDto>();
    [JsonIgnore]
    public DocumentBarcodeDto? DocumentBarcode { get; set; }
    [JsonIgnore]
    public DocumentCategoryDto? DocumentCategory { get; set; } = null!;
    [JsonIgnore]
    public DocumentTypeDto? DocumentType { get; set; } = null!;
}
public class DocumentBarcodeDto : BaseDtoType<DocumentBarcodeDto, Entities.DocumentBarcode>
{
    public Guid DocumentId { get; set; }
    public Guid BarcodeId { get; set; }

    [JsonIgnore]
    public BarcodeDto? Barcode { get; set; } = null!;
    [JsonIgnore]
    public DocumentDto? Document { get; set; } = null!;
}
public class DocumentCategoryDto : BaseDtoReferenceType<DocumentCategoryDto, Entities.DocumentCategory>
{
    [JsonIgnore]
    public List<DocumentDto> Documents { get; set; } = new List<DocumentDto>();
}
public class DocumentTypeDto : BaseDtoReferenceType<DocumentTypeDto, Entities.DocumentType>
{
    [JsonIgnore]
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
}
public class InventoryDto : BaseDtoType<InventoryDto, Entities.Inventory>
{
    public Guid? ParentId { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid WarehouseLocationId { get; set; }
    public Guid ProductId { get; set; }
    public bool IsComposite { get; set; } = false;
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
    public string? Extended1 { get; set; }
    public string? Extended2 { get; set; }
    public string? Extended3 { get; set; }
    public int MinStockLevel { get; set; }
    public int MaxStockLevel { get; set; }
    public int ReOrderLevel { get; set; }
    public bool IsDiscontinued { get; set; }    

    [JsonIgnore]
    public InventoryBarcodeDto? InventoryBarcode { get; set; }
    [JsonIgnore]
    public InventoryStatusDto? InventoryStatus { get; set; }
    [JsonIgnore]
    public IList<InventoryWarehouseLocationDto> InventoryWarehouseLocations { get; set; } = new List<InventoryWarehouseLocationDto>();
    [JsonIgnore]
    public IList<InventoryDto> InverseParent { get; set; } = new List<InventoryDto>();
    [JsonIgnore]
    public InventoryDto? Parent { get; set; }
    [JsonIgnore]
    public ProductDto? Product { get; set; }
    [JsonIgnore]
    public IList<StockAdjustmentItemDto> StockAdjustmentItems { get; set; } = new List<StockAdjustmentItemDto>();
    [JsonIgnore]
    public IList<StockTakeItemDto> StockTakeItems { get; set; } = new List<StockTakeItemDto>();
    [JsonIgnore]
    public IList<StockTicketItemDto> StockTicketItems { get; set; } = new List<StockTicketItemDto>();
    [JsonIgnore]
    public IList<StockTransactionDto> StockTransactions { get; set; } = new List<StockTransactionDto>();
    [JsonIgnore]
    public UOMDto? UOM { get; set; }
    [JsonIgnore]
    public WarehouseDto? Warehouse { get; set; }
    [JsonIgnore]
    public WarehouseLocationDto? WarehouseLocation { get; set; }
    [JsonIgnore]
    public IList<InventoryDto> ChildInventories { get; } = new List<InventoryDto>();
    [JsonIgnore]
    public IList<InventoryDto> ParentInventories { get; } = new List<InventoryDto>();

    [JsonIgnore]
    public IList<PhotoDto> Photos { get; set; } = new List<PhotoDto>();
}

public class InventoryResponse : BaseDtoType<InventoryDto, Entities.Inventory>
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
    public string? Extended1 { get; set; }
    public string? Extended2 { get; set; }
    public string? Extended3 { get; set; }
    public int MinStockLevel { get; set; }
    public int MaxStockLevel { get; set; }
    public int ReOrderLevel { get; set; }
    public bool IsDiscontinued { get; set; }

    public bool IsComposite { get; set; } = false;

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

    [JsonIgnore]
    public BarcodeDto? Barcode { get; set; } = null!;
    [JsonIgnore]
    public InventoryDto? Inventory { get; set; } = null!;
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

    [JsonIgnore]
    public InventoryDto? Inventory { get; set; } = null!;
    [JsonIgnore]
    public WarehouseLocationDto? WarehouseLocation { get; set; } = null!;
}
public class JobCardDto : BaseDtoType<JobCardDto, Entities.JobCard>
{
    public Guid CRMCaseId { get; set; }
    public int JobCardTypeId { get; set; }
    public int CurrentStatusId { get; set; }
    public Guid? AssignedToId { get; set; }

    [JsonIgnore]
    public PersonDto? AssignedTo { get; set; } = null!;
    [JsonIgnore]
    public CRMCaseDto? CRMCase { get; set; } = null!;
    [JsonIgnore]
    public JobCardStatusDto? CurrentStatus { get; set; } = null!;
    [JsonIgnore]
    public IList<JobCardApprovalDto> JobCardApprovals { get; set; } = new List<JobCardApprovalDto>();
    [JsonIgnore]
    public JobCardCaseDetailDto? JobCardCaseDetail { get; set; }
    [JsonIgnore]
    public IList<JobCardOperatingTimeDto> JobCardOperatingTimes { get; set; } = new List<JobCardOperatingTimeDto>();
    [JsonIgnore]
    public IList<JobCardStatusChangeDto> JobCardStatusChanges { get; set; } = new List<JobCardStatusChangeDto>();
    [JsonIgnore]
    public JobCardTypeDto? JobCardType { get; set; } = null!;
    [JsonIgnore]
    public IList<QuestionnaireResponseDto> QuestionnaireResponses { get; set; } = new List<QuestionnaireResponseDto>();
    [JsonIgnore]
    public IList<PhotoDto> Photos { get; set; } = new List<PhotoDto>();
    [JsonIgnore]
    public IList<StockTicketDto> StockTickets { get; set; } = new List<StockTicketDto>();
}
public class JobCardApprovalDto : BaseDtoType<JobCardApprovalDto, Entities.JobCardApproval>
{
    public Guid ApprovalHeaderId { get; set; }
    public Guid ApprovalEvidenceId { get; set; }
    public Guid JobCardId { get; set; }

    [JsonIgnore]
    public JobCardApprovalHeaderDto? ApprovalHeader { get; set; } = null!;
    [JsonIgnore]
    public JobCardDto? JobCard { get; set; } = null!;
}
public class JobCardApprovalHeaderDto : BaseDtoType<JobCardApprovalHeaderDto, Entities.JobCardApprovalHeader>
{
    public Guid ApprovalHeaderId { get; set; }

    [JsonIgnore]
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

    [JsonIgnore]
    public JobCardDto? JobCard { get; set; } = null!;
}
public class JobCardOperatingTimeDto
{
    public Guid Id { get; set; }

    public Guid JobCardId { get; set; }
    public int JobCardStatusId { get; set; }
    public DateTimeOffset RecordedAt { get; set; }
    public string OdometerReading { get; set; } = null!;
    public string GPSCoOrdinates { get; set; } = null!;

    [JsonIgnore]
    public JobCardDto? JobCard { get; set; } = null!;
    [JsonIgnore]
    public JobCardStatusDto? JobCardStatus { get; set; } = null!;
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
    
    public string? GPSCoOrdinates { get; set; }

    public int? ODOReading { get; set; }

    public Guid? AssignedToId { get; set; }

    public string? Comment { get; set; }

    [JsonIgnore]
    public JobCardDto? JobCard { get; set; } = null!;
    [JsonIgnore]
    public JobCardStatusDto? JobCardStatus { get; set; } = null!;

    [JsonIgnore]
    public PersonDto? AssignedTo { get; set; } = null!;
}
public class JobCardTypeDto : BaseDtoReferenceType<JobCardTypeDto, Entities.JobCardType>
{
    [JsonIgnore]
    public IList<CRMCaseRequestTypeDto> CRMCaseRequestTypes { get; } = new List<CRMCaseRequestTypeDto>();
    [JsonIgnore]
    public List<JobCardDto> JobCards { get; set; } = new List<JobCardDto>();
    [JsonIgnore]
    public List<QuestionnaireDto> Questionnaires { get; set; } = new List<QuestionnaireDto>();
}
public class LanguageDto : BaseDtoReferenceType<LanguageDto, Entities.Language>
{
}
public class ManufacturerDto : BaseDtoType<ManufacturerDto, Entities.Manufacturer>
{
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;

    public IList<ProductDto> Products { get; set; } = new List<ProductDto>();
}
public class PaymentMethodDto : BaseDtoReferenceType<PaymentMethodDto, Entities.PaymentMethod>
{
}
public class PersonDto : BaseDtoType<PersonDto, Entities.Person>
{
    public int? UserProfileId { get; set; }
    public int TitleId { get; set; }
    public int GenderId { get; set; }
    public int? DesignationId { get; set; }
    public string? FirstName { get; set; } = null!;
    public string? Surname { get; set; } = null!;
    public string? OtherName { get; set; } = null!;
    public DateTime? DOB { get; set; }
    public string? IDNumber { get; set; } = null!;
    public string? PassportNumber { get; set; } = null!;    
    public DateTime? PassportExpiryDate { get; set; }
    public string? PermitType { get; set; }
    public DateTime? PermitExpiryDate { get; set; }
    public string? PermitConditions { get; set; }
    public DateTime? PermitDateIssued { get; set; }
    public string? EmployeeNumber { get; set; } = null!;
    public string? Department { get; set; } = null!;
    public Guid? ids_usr_sub { get; set; }
    public string? EmailAddress { get; set;} = null!;
    public string? ContactNumber { get; set;} = null!;
    public bool IsDriver { get; set; }

    public string? LicenceNo { get; set; }

    public DateTimeOffset? LicenceIssueDate { get; set; }

    public DateTimeOffset? LicenceExpiryDate { get; set; }

    public bool? LicenceStatus { get; set; }

    public string? LicenceCode { get; set; }

    public string? Comment { get; set; }

    [JsonIgnore]
    public DesignationDto? Designation { get; set; }
    [JsonIgnore]
    public GenderDto? Gender { get; set; } = null!;
    [JsonIgnore]
    public TitleDto? Title { get; set; } = null!;
    [JsonIgnore]
    public WarehouseDto? Warehouse { get; set; }
    [JsonIgnore]
    public IList<CompanyDto> Companies { get; } = new List<CompanyDto>();
    [JsonIgnore]
    public IList<CompanyDto> PersonCompanyAccess { get; } = new List<CompanyDto>();
    [JsonIgnore]
    public IList<WarehouseDto> PersonWarehouseAccess { get; } = new List<WarehouseDto>();

    [JsonIgnore]
    public IList<JobCardDto> JobCards { get; } = new List<JobCardDto>();
}
public class PhotoDto : BaseDtoType<PhotoDto, Entities.Photo>
{
    public string FileName { get; set; } = null!;
    public string ServerPath { get; set; } = null!;
    public string HashId { get; set; } = null!;
    public string MimeType { get; set; } = null!;

    [JsonIgnore]
    public List<PhotoTagDto> PhotoTags { get; set; } = new List<PhotoTagDto>();
    [JsonIgnore]
    public List<BarcodeDto> Barcodes { get; set; } = new List<BarcodeDto>();
    [JsonIgnore]
    public List<InventoryDto> Inventories { get; set; } = new List<InventoryDto>();
    [JsonIgnore]
    public List<JobCardDto> JobCards { get; set; } = new List<JobCardDto>();
    [JsonIgnore]
    public List<ProductDto> Products { get; set; } = new List<ProductDto>();
    [JsonIgnore]
    public List<StockTicketDto> StockTickets { get; set; } = new List<StockTicketDto>();
}
public class PhotoTagDto : BaseDtoType<PhotoTagDto, Entities.PhotoTag>
{
    public Guid PhotoId { get; set; }
    public string Tag { get; set; } = null!;

    [JsonIgnore]
    public PhotoDto? Photo { get; set; } = null!;
}
public class ProductDto : BaseDtoType<ProductDto, Entities.Product>
{
    public Guid? ParentProductId { get; set; }
    public Guid SupplierId { get; set; }
    public int ProductClassId { get; set; }
    public int ProductStatusId { get; set; }
    public int ProductTypeId { get; set; }
    public int ProductCategoryId { get; set; }
    public Guid? ManufacturerId { get; set; }
    public bool IsComposite { get; set; } = false;
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public double UnitPrice { get; set; }
    public int CurrencyId { get; set; } = 5!;
    public bool EnforceUniqueness { get; set; }
    public bool IsDiscontinued { get; set; }
    public int? mig_prod_id { get; set; }

    public bool IsAsset { get; set; }
    public string ExternalCode { get; set; }

    [JsonIgnore]
    public IList<InventoryDto> Inventories { get; set; } = new List<InventoryDto>();
    [JsonIgnore]
    public IList<ProductDto> InverseParentProduct { get; } = new List<ProductDto>();
    [JsonIgnore]
    public ManufacturerDto? Manufacturer { get; set; }
    [JsonIgnore]
    public ProductDto? ParentProduct { get; set; }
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
    public IList<ProductDto> ChildProducts { get; } = new List<ProductDto>();
    [JsonIgnore]
    public IList<ProductDto> ParentProducts { get; } = new List<ProductDto>();

    [JsonIgnore]
    public IList<PhotoDto> Photos { get; set; } = new List<PhotoDto>();
  
    
}
public class ProductCategoryDto : BaseDtoReferenceType<ProductCategoryDto, Entities.ProductCategory>
{
    [JsonIgnore]
    public List<ProductDto> Products { get; set; } = new List<ProductDto>();
}
public class ProductClassDto : BaseDtoReferenceType<ProductClassDto, Entities.ProductClass>
{
    [JsonIgnore]
    public List<ProductDto> Products { get; set; } = new List<ProductDto>();
}
public class ProductStatusDto : BaseDtoReferenceType<ProductStatusDto, Entities.ProductStatus>
{
    public List<ProductDto> Products { get; set; } = new List<ProductDto>();
}
public class ProductTypeDto : BaseDtoReferenceType<ProductTypeDto, Entities.ProductType>
{
    [JsonIgnore]
    public IList<ProductDto> Products { get; set; } = new List<ProductDto>();
}
public class ProvinceDto : BaseDtoReferenceType<ProvinceDto, Entities.Province>
{
    public int CountryId { get; set; }

    [JsonIgnore]
    public IList<AddressDto> Addresses { get; set; } = new List<AddressDto>();
    [JsonIgnore]
    public CountryDto? Country { get; set; } = null!;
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

    [JsonIgnore]
    public PushNotificationTypeDto? PushNotificationType { get; set; } = null!;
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
    public bool IsMedia { get; set; } = false!;

    [JsonIgnore]
    public List<QuestionResponseDto> QuestionResponses { get; set; } = new List<QuestionResponseDto>();
    [JsonIgnore]
    public QuestionSectionDto? QuestionSection { get; set; } = null!;
    [JsonIgnore]
    public QuestionnaireDto? Questionnaire { get; set; } = null!;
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

    [JsonIgnore]
    public List<QuestionResponseDto> QuestionResponses { get; set; } = new List<QuestionResponseDto>();
    [JsonIgnore]
    public QuestionnaireDto? Questionnaire { get; set; } = null!;
    [JsonIgnore]
    public List<JobCardDto> JobCards { get; } = new List<JobCardDto>();
}
public class QuestionnaireStatusDto : BaseDtoReferenceType<QuestionnaireStatusDto, Entities.QuestionnaireStatus>
{
}
public class QuestionResponseDto : BaseDtoType<QuestionResponseDto, Entities.QuestionResponse>
{
    public Guid QuestionId { get; set; }    
    public Guid JobCardId { get; set; }
    public Guid QuestionnaireId { get; set; }
    public string Description { get; set; } = null!;

    [JsonIgnore]
    public QuestionDto? Question { get; set; } = null!;
    [JsonIgnore]
    public QuestionnaireResponseDto? QuestionnaireResponse { get; set; } = null!;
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
    public int? ProvinceId { get; set; }
    public string? SubDistrict { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string? MagisterialDistrict { get; set; }
    public string? PostalCode { get; set; }
    public int? mig_mag_district_id { get; set; }
    public int? mig_district_id { get; set; }
    public int SortId { get; set; }
    public bool IsPrimary { get; set; }

    //[JsonIgnore]
    //public IList<CompanyDto> Companies { get; set; } = new List<CompanyDto>();
    //public CountryDto Country { get; set; } = null!;
    //public ProvinceDto Province { get; set; } = null!;
    //public IList<WarehouseDto> PersonWarehouseAccess { get; set; } = new List<WarehouseDto>();
    //public IList<SuburbDto> Suburbs { get; set; } = new List<SuburbDto>();
}
public class RetailerNoteDto : BaseDtoType<RetailerNoteDto, Entities.RetailerNote>
{
    public Guid RetailerId { get; set; }
    public string Description { get; set; } = null!;

    [JsonIgnore]
    public RetailerProfileDto? Retailer { get; set; } = null!;
}
public class RetailerProfileDto : BaseDtoType<RetailerProfileDto, Entities.RetailerProfile>
{
    public Guid CompanyId { get; set; }

    public int? RetailerStatusId { get; set; }

    public int? RetailerTypeId { get; set; }

    public string RetailerId { get; set; } = null!;

    public string? ReportToRetailerId { get; set; }

    public string? BillToRetailerId { get; set; }

    public string? Code { get; set; } = null!;

    public int? OnlineTypeId { get; set; }

    public string? ESConnectId { get; set; }

    public string? OnlinePriv { get; set; } = null!;

    public int? ITCRiskTypeId { get; set; }

    public double? ITCRiskScore { get; set; }

    public decimal? DepositAmount { get; set; } = null!;

    public DateTime? DepositPaid { get; set; }

    public decimal? PrefundDeposit { get; set; }

    public bool? Prefunded { get; set; }

    public string? DepositReference { get; set; }

    public DateTime? TerminalInstructionDate { get; set; }

    public string? DDRID { get; set; }

    public int? RouteNumber { get; set; }

    public bool IsAutoCash { get; set; }

    public DateTimeOffset? ContractExpiryDate { get; set; }

    public int? CommissionClassId { get; set; }

    public int? CashingTypeId { get; set; }

    public int? StoreTypeId { get; set; }

    public string? StoreType { get; set; }

    public string? B2BChannelId { get; set; }

    public string? ApprovedBy { get; set; }

    public int? MagisterialDistrictId { get; set; }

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

    public virtual DistrictDto? MagisterialDistrict { get; set; }

    public string? WeeklySalesLimit { get; set; }

    //[JsonIgnore]
    //public ITCRiskTypeDto? ITCRiskType { get; set; } = null!;

    //[JsonIgnore]
    //public CashingTypeDto? CashingType { get; set; } = null!;

    //[JsonIgnore]
    //public OnlineTypeDto? OnlineType { get; set; } = null!;    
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
    public string? TellerNumber { get; set; } = null!;
    public string? RetailerId { get; set;} = null!;
    public int TellerTypeId { get; set; } = 0!;
    public int FromId { get; set; } = 0;
    public int ToId { get; set; } = 0;
    public int? TemplateId { get; set; } = null!;
    public string DefaultLangCode { get; set; } = null!;
    public string FinancialClass { get; set; } = null!;
    public int TellerSSTId { get; set; }

    [JsonIgnore]
    public RetailerProfileDto? RetailerProfile { get; set; }

    [JsonIgnore]
    public TellerTypeDto? TellerType { get; set; }
}
public class RetailerTerminalDto : BaseDtoType<RetailerTerminalDto, Entities.RetailerTerminal>
{
    public Guid CompanyId { get; set; }
    public int TerminalTypeId { get; set; }
    public Guid? RetailerTellerId { get; set; }
    public string? RetailerId { get; set; } = null!;
    public string? TerminalNumber { get; set; } = null!;
    public int FromId { get; set; } = 0!;
    public int ToId { get; set; } = 0!;
    public int? TemplateId { get; set; } = null!;
    public int FinancialClassId { get; set; }
    public int CommissionClassId { get; set; }
    public DateTimeOffset? ActivationDate { get; set; }

    [JsonIgnore]
    public RetailerProfileDto? RetailerProfile { get; set; }
    [JsonIgnore]
    public TerminalTypeDto? TerminalType { get; set; }

    public virtual TemplateNameDTO? Template { get; set; }
}

public class TemplateNameDTO : BaseDtoReferenceType<TemplateNameDTO, Entities.TemplateName>
{
    public int Id { get; set; }

    public string? Code { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<RetailerTellerDto> RetailerTellers { get; } = new List<RetailerTellerDto>();

    public virtual ICollection<RetailerTerminalDto> RetailerTerminals { get; } = new List<RetailerTerminalDto>();
}
public class RetailerTypeDto : BaseDtoReferenceType<RetailerTypeDto, Entities.RetailerType>
{
    [JsonIgnore]
    public IList<RetailerProfileDto> RetailerProfiles { get; set; } = new List<RetailerProfileDto>();
}
public class RouteDto : BaseDtoReferenceType<RouteDto, Entities.Route>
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

    [JsonIgnore]
    public InventoryDto? Inventory { get; set; } = null!;
    [JsonIgnore]
    public StockAdjustmentHeaderDto? StockAdjustmentHeader { get; set; } = null!;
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

    [JsonIgnore]
    public AccountingPeriodDto? AccountingPeriod { get; set; } = null!;
    [JsonIgnore]
    public List<StockTakeApprovalDto> StockTakeApprovals { get; set; } = new List<StockTakeApprovalDto>();
    [JsonIgnore]
    public List<StockTakeItemDto> StockTakeItems { get; set; } = new List<StockTakeItemDto>();
    [JsonIgnore]
    public StockTakeStatusDto? StockTakeStatus { get; set; } = null!;
    [JsonIgnore]
    public WarehouseDto? Warehouse { get; set; } = null!;
}
public class StockTakeApprovalDto : BaseDtoType<StockTakeApprovalDto, Entities.StockTakeApproval>
{
    public Guid ApprovalHeaderId { get; set; }
    public Guid ApprovalEvidenceId { get; set; }
    public Guid StockTakeId { get; set; }

    [JsonIgnore]
    public StockTakeDto? StockTake { get; set; } = null!;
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

    [JsonIgnore]
    public InventoryDto? Inventory { get; set; } = null!;
    [JsonIgnore]
    public StockTakeDto? StockTake { get; set; } = null!;
    [JsonIgnore]
    public StockTakeItemStatusDto? StockTakeItemStatus { get; set; } = null!;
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
    public Guid FromWarehouseId { get; set; }
    public Guid ToWarehouseId { get; set; }
    public string? Description { get; set; }
    public string? TrackingNo { get; set; }
    public string? TicketNo { get; set; }
    public string? HashId { get; set; }
    public string? Notes { get; set; }
    public Guid? ParentId { get; set; }

    [JsonIgnore]
    public WarehouseDto? FromWarehouse { get; set; } = null!;
    [JsonIgnore]
    public WarehouseDto? ToWarehouse { get; set; } = null!;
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
public class StockTicketApprovalEvidenceDto : BaseDtoType<StockTicketApprovalEvidenceDto, Entities.StockTicketApprovalEvidence>
{
    public Guid StockTicketApprovalHeaderId { get; set; }
    public string ActionRequestUrl { get; set; } = null!;
    public Guid PersonId { get; set; }
    public Guid WarehouseId { get; set; }
    public string Note { get; set; } = null!;
    public int ApprovalEvidenceStatusId { get; set; }

    [JsonIgnore]
    public ApprovalEvidenceStatusDto ApprovalEvidenceStatus { get; set; } = null!;
    [JsonIgnore]
    public PersonDto Person { get; set; } = null!;
    [JsonIgnore]
    public IList<StockTicketApprovalEvidenceChangeDto> StockTicketApprovalEvidenceChanges { get; } = new List<StockTicketApprovalEvidenceChangeDto>();
    [JsonIgnore]
    public StockTicketApprovalHeaderDto StockTicketApprovalHeader { get; set; } = null!;
    [JsonIgnore]
    public WarehouseDto Warehouse { get; set; } = null!;
}
public class StockTicketApprovalEvidenceChangeDto : BaseDtoReferenceType<StockTicketApprovalEvidenceChangeDto, Entities.StockTicketApprovalEvidenceChange>
{
    public Guid StockTicketApprovalEvidenceId { get; set; }
    public int ApprovalEvidenceStatusId { get; set; }
    public string Note { get; set; } = null!;
    public bool IsDeleted { get; set; }

    public ApprovalEvidenceStatusDto ApprovalEvidenceStatus { get; set; } = null!;
    public StockTicketApprovalEvidence StockTicketApprovalEvidence { get; set; } = null!;
}
public class StockTicketApprovalHeaderDto : BaseDtoType<StockTicketApprovalHeaderDto, Entities.StockTicketApprovalHeader>
{
    public Guid StockTicketApprovalHeaderId { get; set; }
    public Guid ApprovalId { get; set; }
    public Guid StockTicketId { get; set; }

    [JsonIgnore]
    public ApprovalDto Approval { get; set; } = null!;
    [JsonIgnore]
    public IList<StockTicketApprovalEvidenceDto> StockTicketApprovalEvidences { get; } = new List<StockTicketApprovalEvidenceDto>();
}
public class StockTicketItemDto : BaseDtoType<StockTicketItemDto, Entities.StockTicketItem>
{    
    public Guid StockTicketId { get; set; }
    public int? StockTicketItemStatusId { get; set; }
    public Guid InventoryId { get; set; }
    public string? SerialNumber { get; set; }
    public string? Barcode { get; set; }
    public int Quantity { get; set; }

    [JsonIgnore]
    public InventoryDto? Inventory { get; set; }
    [JsonIgnore]
    public ProductDto? Product { get; set; } = null!;
    [JsonIgnore]
    public StockTicketDto? StockTicket { get; set; } = null!;
    public string? Notes { get; set; }
}
public class StockTicketItemStatusDto : BaseDtoReferenceType<StockTicketItemStatusDto, Entities.StockTicketItemStatus>
{
    public int StockTicketTypeId { get; set; }
}
public class StockTicketStatusDto : BaseDtoReferenceType<StockTicketStatusDto, Entities.StockTicketStatus>
{
}
public class StockTicketStatusChangeDto : BaseDtoReferenceType<StockTicketStatusChangeDto, Entities.StockTicketStatusChange>
{
    public bool IsDeleted { get; set; }
    public Guid StockTicketId { get; set; }
    public int StockTicketStatusId { get; set; }
}
public class StockTicketTypeDto : BaseDtoReferenceType<StockTicketTypeDto, Entities.StockTicketType>
{
    [JsonIgnore]
    public List<StockTicketWorkflowDto> StockTicketWorkflows { get; set; } = new List<StockTicketWorkflowDto>();
    [JsonIgnore]
    public List<StockTicketDto> StockTickets { get; set; } = new List<StockTicketDto>();
}
public class StockTicketWorkflowDto : BaseDtoType<StockTicketWorkflowDto, Entities.StockTicketWorkflow>
{
    public Guid WorkflowId { get; set; }
    public int? WarehouseTypeID { get; set; }
    public string? ProcessTypeCode { get; set; }
    public string TypicalRoleType { get; set; } = null!;
    public int? NoteTypeId { get; set; }

    public int? FromStatusId { get; set; }
    public int? StockTicketWorkflowActionId { get; set; }
    public int? ToStatusId { get; set; }
    public bool RequireApproval { get; set; }
    public bool WriteTransaction { get; set; }
    public int TransactEndPoint { get; set; }
    public bool CanEdit { get; set; }
    public string ExtendedActionTypeHandler { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int SortId { get; set; }

    [JsonIgnore]
    public StockTicketStatusDto? FromStatus { get; set; }
    [JsonIgnore]
    public StockTicketTypeDto? NoteType { get; set; }
    [JsonIgnore]
    public StockTicketWorkflowActionDto? StockTicketWorkflowAction { get; set; }
    [JsonIgnore]
    public StockTicketStatusDto? ToStatus { get; set; }
    [JsonIgnore]
    public WarehouseTypeDto? WarehouseType { get; set; }
    [JsonIgnore]
    public WorkflowDto? Workflow { get; set; } = null!;
}
public class StockTicketWorkflowActionDto : BaseDtoReferenceType<StockTicketWorkflowActionDto, Entities.StockTicketWorkflowAction>
{
    [JsonIgnore]
    public IList<StockTicketWorkflowDto> StockTicketWorkflows { get; set; } = new List<StockTicketWorkflowDto>();
}
public class StockTransactionDto : BaseDtoType<StockTransactionDto, Entities.StockTransaction>
{
    public Guid StockTicketId { get; set; }
    public Guid WareHouseId { get; set; }
    public Guid InventoryId { get; set; }
    public int Quantity { get; set; }
    public int Movement { get; set; }

    [JsonIgnore]
    public InventoryDto? Inventory { get; set; } = null!;
    [JsonIgnore]
    public StockTicketDto? StockTicket { get; set; } = null!;
    [JsonIgnore]
    public WarehouseDto? WareHouse { get; set; } = null!;
}
public class StoreTypeDto : BaseDtoReferenceType<StoreTypeDto, Entities.StoreType>
{
    [JsonIgnore]
    public IList<RetailerProfileDto> RetailerProfiles { get; set; } = new List<RetailerProfileDto>();
}
public class SuburbDto : BaseDtoReferenceType<SuburbDto, Entities.Suburb>
{
    public int ProvinceId { get; set; }
    public string CultureInfo { get; set; } = null!;

    [JsonIgnore]
    public ProvinceDto? Province { get; set; } = null!;
    [JsonIgnore]
    public IList<RegionDto> Regions { get; } = new List<RegionDto>();
}
public class SupplierDto : BaseDtoType<SupplierDto, Entities.Supplier>
{
    public Guid CompanyId { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;

    [JsonIgnore]
    public CompanyDto? Company { get; set; } = null!;
    [JsonIgnore]
    public IList<ProductDto> Products { get; set; } = new List<ProductDto>();
}
public class TbldberrorLogDto
{
    public int DbErrorId { get; set; }

    public int DbErrorNumber { get; set; }

    public string? DbErrorMsg { get; set; }

    public DateTime DbErrorDate { get; set; }

    public string? DbErrorLocation { get; set; }
}
public class TellerTypeDto : BaseDtoReferenceType<TellerTypeDto, Entities.TellerType>
{
    [JsonIgnore]
    public IList<RetailerTellerDto> RetailerTellers { get; set; } = new List<RetailerTellerDto>();
}
public class TerminalTypeDto : BaseDtoReferenceType<TerminalTypeDto, Entities.TerminalType>
{
    public bool IsDefault { get; set; } = false;

    [JsonIgnore]
    public IList<RetailerTerminalDto> RetailerTerminals { get; set; } = new List<RetailerTerminalDto>();
}
public class TitleDto : BaseDtoReferenceType<TitleDto, Entities.Title>
{
}
public class UOMDto : BaseDtoReferenceType<UOMDto, Entities.UOM>
{
    public int? UOMCategoryId { get; set; }
    [JsonIgnore]
    public List<InventoryDto> Inventories { get; set; } = new List<InventoryDto>();
    [JsonIgnore]
    public UOMCategoryDto? UOMCategory { get; set; } = null!;
}
public class UOMCategoryDto : BaseDtoReferenceType<UOMCategoryDto, Entities.UOMCategory>
{
    [JsonIgnore]
    public IList<UOMDto> UOMs { get; set; } = new List<UOMDto>();
}
public class UserProfileDto : BaseDtoReferenceType<UserProfileDto, Entities.UserProfile>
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
    public bool IsLocked { get; set; }

    [JsonIgnore]
    public PersonDto? Manager { get; set; }
    [JsonIgnore]
    public IList<PersonDto> PersonWarehouseAccess { get; } = new List<PersonDto>();
}
public class WarehouseBarcodeDto : BaseDtoType<WarehouseBarcodeDto, Entities.WarehouseBarcode>
{
    public Guid WarehouseId { get; set; }
    public Guid BarcodeId { get; set; }
    public Guid ReferenceNo { get; set; }

    [JsonIgnore]
    public BarcodeDto? Barcode { get; set; } = null!;
    [JsonIgnore]
    public WarehouseDto? Warehouse { get; set; } = null!;
}
public class WarehouseCertificateDto : BaseDtoType<WarehouseCertificateDto, Entities.WarehouseCertificate>
{
    public Guid WarehouseId { get; set; }
    public byte[] CertContent { get; set; } = Array.Empty<byte>();
    public string FriendlyName { get; set; } = null!;
    public string Thumbprint { get; set; } = null!;
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }

    [JsonIgnore]
    public WarehouseDto? Warehouse { get; set; } = null!;
}
public class WarehouseLocationDto : BaseDtoType<WarehouseLocationDto, Entities.WarehouseLocation>
{
    public Guid WarehouseId { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Store { get; set; } = null!;
    public string BinNumber { get; set; } = null!;

    [JsonIgnore]
    public List<InventoryDto> Inventories { get; set; } = new List<InventoryDto>();
    [JsonIgnore]
    public IList<InventoryWarehouseLocationDto> InventoryWarehouseLocations { get; set; } = new List<InventoryWarehouseLocationDto>();
    [JsonIgnore]
    public WarehouseDto? Warehouse { get; set; } = null!;
    [JsonIgnore]
    public WarehouseLocationBarcodeDto? WarehouseLocationBarcode { get; set; }
}
public class WarehouseLocationBarcodeDto : BaseDtoType<WarehouseLocationBarcodeDto, Entities.WarehouseLocationBarcode>
{
    public Guid WarehouseLocationId { get; set; }
    public Guid BarcodeId { get; set; }

    [JsonIgnore]
    public BarcodeDto? Barcode { get; set; } = null!;
    [JsonIgnore]
    public WarehouseLocationDto? WarehouseLocation { get; set; } = null!;
}
public class WarehouseNotificationDto : BaseDtoType<WarehouseNotificationDto, Entities.WarehouseNotification>
{
    public int EventTypeId { get; set; }

    [JsonIgnore]
    public EventTypeDto? EventType { get; set; } = null!;
}
public class WarehouseTypeDto : BaseDtoReferenceType<WarehouseTypeDto, Entities.WarehouseType>
{
    public bool IsOperational { get; set; }

    [JsonIgnore]
    public IList<StockTicketWorkflowDto> StockTicketWorkflows { get; set; } = new List<StockTicketWorkflowDto>();
    [JsonIgnore]
    public List<WarehouseDto> Warehouses { get; set; } = new List<WarehouseDto>();
}

public partial class WHTClassDto : BaseDtoReferenceType<WHTClassDto, Entities.WHTClass>
{
    public int Id { get; set; }

    public int WHTTypeId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public double WHTSalesAmount { get; set; }

    public double WHTValidationAmount { get; set; }

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
    [JsonIgnore]
    public virtual ICollection<Company> Companies { get; } = new List<Company>();
    [JsonIgnore]

    public virtual WHTType? WHTType { get; set; }
}
public partial class WHTTypeDto : BaseDtoReferenceType<WHTTypeDto, Entities.WHTType>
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
    public virtual ICollection<WHTClass> WHTClasses { get; } = new List<WHTClass>();
}
public class WorkflowDto : BaseDtoType<WorkflowDto, Entities.Workflow>
{
    public int WorkflowTypeId { get; set; }

    [JsonIgnore]
    public IList<StockTicketWorkflowDto> StockTicketWorkflows { get; set; } = new List<StockTicketWorkflowDto>();
    [JsonIgnore]
    public IList<CRMCaseWorkflowDto> CRMCaseWorkflow { get; set; } = new List<CRMCaseWorkflowDto>();
    [JsonIgnore]
    public IList<CompanyWorkflowDto> CompanyWorkflows { get; } = new List<CompanyWorkflowDto>();
    [JsonIgnore]
    public WorkflowTypeDto? WorkflowType { get; set; } = null!;
}
public class WorkflowTypeDto : BaseDtoReferenceType<WorkflowTypeDto, Entities.WorkflowType>
{
}
public class CurrencyDto : BaseDtoReferenceType<CurrencyDto, Entities.Currency>
{
    [JsonIgnore]
    public List<CurrencyDto> Currencies { get; set; } = new List<CurrencyDto>();
}

public class RoleClaimDto
{
    public int Id { get; set; }

    public Guid RoleId { get; set; }

    public string? ClaimType { get; set; }

    public string? ClaimValue { get; set; }
}

public class RetailerImportDetailDTO
{    
    public Guid CompanyId { get; set; }
    public string CompanyName { get; set; }
    public string RetailerId { get; set; }
    public string ModifiedBy { get; set; }
    public DateTime ModifiedDate { get; set; }
}

public class VATTypeDto : BaseDtoType<VATTypeDto, Entities.VATType>
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime Created { get; set; }
    public Guid CreatedBy { get; set; }
    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }    

    public DateTime? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
    [JsonIgnore]
    public virtual ICollection<CompanyDto> Companies { get; } = new List<CompanyDto>();

}
public class B2BChannelDto : BaseDtoType<B2BChannelDto, Entities.B2BChannel>
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime Created { get; set; }
    public Guid CreatedBy { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

}

public class BusinessDayDto : BaseDtoType<BusinessDayDto, Entities.BusinessDay>
{
    public int Id { get; set; }

    public string Day { get; set; } = null!;

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? Created { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CompanyBusinessHourDto> CompanyBusinessHours { get; } = new List<CompanyBusinessHourDto>();

}

public class CompanyBusinessHourDto : BaseDtoType<CompanyBusinessHourDto, Entities.CompanyBusinessHour>
{
    public int Id { get; set; }

    public int BusinessDayId { get; set; }

    public Guid CompanyId { get; set; }

    public TimeSpan? OpenTime { get; set; }

    public TimeSpan? CloseTime { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? Created { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public virtual BusinessDayDto? BusinessDay { get; set; }

    [JsonIgnore]
    public virtual CompanyDto? Company { get; set; }

}

public class GroupOptionDto : BaseDtoType<GroupOptionDto, Entities.GroupOption>
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; }
    public DateTime Created { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
    [JsonIgnore]
    public virtual ICollection<CompanyDto> Companies { get; } = new List<CompanyDto>();

}

public class KeyAccountOptionDto : BaseDtoType<KeyAccountOptionDto, Entities.KeyAccountOption>
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; }
    public DateTime Created { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
    [JsonIgnore]
    public virtual ICollection<CompanyDto> Companies { get; } = new List<CompanyDto>();

}

public class RetailerTellerAuditDto : BaseDtoType<RetailerTellerAuditDto, Entities.RetailerTellerAudit>
{
    public Guid HistoryId { get; set; }

    public int VersionId { get; set; }

    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public string TellerNumber { get; set; } = null!;

    public int TellerTypeId { get; set; }

    public int? TemplateId { get; set; }

    public string DefaultLangCode { get; set; } = null!;

    public string FinancialClass { get; set; } = null!;

    public int TellerSSTId { get; set; }

    public int? mig_tell_id { get; set; }

    public int? mig_comp_id { get; set; }

    public string? mig_status { get; set; }

    public string? mig_user_id { get; set; }

    public string? mig_user_name { get; set; }

    public string? mig_pwd { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
}

public class RetailerTerminalAuditDto : BaseDtoType<RetailerTerminalAuditDto, Entities.RetailerTerminalAudit>
{
    public Guid HistoryId { get; set; }

    public int VersionId { get; set; }

    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public int? TerminalTypeId { get; set; }

    public Guid? RetailerTellerId { get; set; }

    public string TerminalNumber { get; set; } = null!;

    public int? TemplateId { get; set; }

    public int FinancialClassId { get; set; }

    public int CommissionClassId { get; set; }

    public DateTimeOffset? ActivationDate { get; set; }

    public int? mig_term_id { get; set; }

    public int? mig_tell_id { get; set; }

    public string? mig_esconnectid { get; set; }

    public string? mig_es_updated { get; set; }

    public string? mig_serialno { get; set; }

    public int? mig_print_id { get; set; }

    public int? mig_term1_id { get; set; }

    public string? mig_printer_serialno { get; set; }

    public string? mig_router_serialno { get; set; }

    public string? mig_tktchkr_serialno { get; set; }

    public string? mig_transmtr_serialno { get; set; }

    public string? mig_term_inst_date { get; set; }

    public string? mig_term_deinst_date { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
}
public class JobCardDocumentDto : BaseDtoType<JobCardDocumentDto, Entities.JobCardDocument>
{
    public Guid JobCardId { get; set; }
    public Guid DocumentId { get; set; }
    public Guid ReferenceNo { get; set; }

    [JsonIgnore]
    public JobCardDto JobCard { get; set; } = null!;
    public DocumentDto Document { get; set; } = null!;
}

public class VehicleFuelSlipDocumentDto : BaseDtoType<VehicleFuelSlipDocumentDto, Entities.VehicleFuelSlipDocument>
{
    public Guid VehicleFuelId { get; set; }
    public Guid DocumentId { get; set; }
    public Guid ReferenceNo { get; set; }

    [JsonIgnore]
    public VehicleFuelDto VehicleFuel { get; set; } = null!;
    [JsonIgnore]
    public DocumentDto Document { get; set; } = null!;
}

public class SalesAreaDto : BaseDtoType<SalesAreaDto, Entities.SalesArea>
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
    [JsonIgnore]
    public virtual ICollection<AddressDto> Addresses { get; } = new List<AddressDto>();
}

public class TemplateNameDto : BaseDtoType<TemplateNameDto, Entities.TemplateName>
{
    public int Id { get; set; }

    public string? Code { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
    [JsonIgnore]
    public virtual ICollection<RetailerTellerDto> RetailerTellers { get; } = new List<RetailerTellerDto>();
    [JsonIgnore]

    public virtual ICollection<RetailerTerminalDto> RetailerTerminals { get; } = new List<RetailerTerminalDto>();
}

public class DailyStartEndTimeDto : BaseDtoType<DailyStartEndTimeDto, Entities.DailyStartEndTime>
{
    public Guid PersonId { get; set; }

    public Guid RegionId { get; set; }
    public Guid CRMTeamId { get; set; }

    public string VehicleRegNo { get; set; } = null!;

    public DateTime CurrentDate { get; set; }

    public TimeSpan StartTime { get; set; }

    public TimeSpan? EndTime { get; set; }

    [JsonIgnore]
    public PersonDto? Person { get; set; }
    [JsonIgnore]
    public RegionDto? Region { get; set; }
    [JsonIgnore]
    public CRMTeam? CRMTeam { get; set; }


}

public class JobCardActivityDto : BaseDtoType<JobCardActivityDto, Entities.JobCardActivity>
{
    public Guid Id { get; set; }

    public int JobCardTypeId { get; set; }

    public string Description { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public List<JobCardActivityItemDto> JobCardActivityItems { get; } = new List<JobCardActivityItemDto>();
    [JsonIgnore]
    public List<JobCardActivityResponseDto> JobCardActivityResponses { get; } = new List<JobCardActivityResponseDto>();

    [JsonIgnore]
    public JobCardTypeDto? JobCardType { get; set; }
}

public class JobCardActivitySectionDto : BaseDtoType<JobCardActivitySectionDto, Entities.JobCardActivitySection>
{
    public int Id { get; set; }

    public Guid JobCardActivityId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public List<JobCardActivityItemDto> JobCardActivityItems { get; } = new List<JobCardActivityItemDto>();
}

public class JobCardActivityItemDto : BaseDtoType<JobCardActivityItemDto, Entities.JobCardActivityItem>
{
    public Guid Id { get; set; }

    public Guid JobCardActivityId { get; set; }

    public int JobCardActivitySectionId { get; set; }

    public string Description { get; set; } = null!;

    public string ControlTypeName { get; set; } = null!;

    public string ValueTypeName { get; set; } = null!;

    public int Photos { get; set; }

    public bool Madatory { get; set; }

    public string BindTo { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public JobCardActivityDto? JobCardActivity { get; set; }

    [JsonIgnore]
    public List<JobCardActivityItemResponseDto> JobCardActivityItemResponses { get; } = new List<JobCardActivityItemResponseDto>();

    [JsonIgnore]
    public JobCardActivitySectionDto? JobCardActivitySection { get; set; }
}

public class JobCardActivityItemResponseDto : BaseDtoType<JobCardActivityItemResponseDto, Entities.JobCardActivityItemResponse>
{
    public Guid Id { get; set; }

    public Guid JobCardId { get; set; }

    public Guid JobCardActivityItemId { get; set; }

    public string ResponseValue { get; set; } = null!;

    public bool? IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public JobCardDto? JobCard { get; set; }
    [JsonIgnore]
    public JobCardActivityItemDto? JobCardActivityItem { get; set; }
}

public class JobCardActivityResponseDto : BaseDtoType<JobCardActivityResponseDto, Entities.JobCardActivityResponse>
{
    public Guid JobCardId { get; set; }

    public Guid JobCardActivityId { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public JobCardDto? JobCard { get; set; }

    [JsonIgnore]
    public JobCardActivityDto? JobCardActivity { get; set; }
}

public class JobCardActivityStatusDto : BaseDtoType<JobCardActivityStatusDto, Entities.JobCardActivityStatus>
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
}

public class JobCardActivityWorkflowDto : BaseDtoType<JobCardActivityWorkflowDto, Entities.JobCardActivityWorkflow>
{
    public Guid Id { get; set; }

    public Guid WorkflowId { get; set; }

    public int? JobCardTypeId { get; set; }

    public string? ProcessTypeCode { get; set; }

    public string TypicalRoleType { get; set; } = null!;

    public int FromStatusId { get; set; }

    public int? JobCardActivityWorkFlowActionId { get; set; }

    public int? ToStatusId { get; set; }

    public bool RequireApproval { get; set; }

    public bool CanEdit { get; set; }

    public string ExtendedActionTypeHandler { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
    [JsonIgnore]
    public JobCardActivityWorkflowActionDto? JobCardActivityWorkFlowAction { get; set; }
    [JsonIgnore]
    public JobCardTypeDto? JobCardType { get; set; }
    [JsonIgnore]
    public WorkflowDto? Workflow { get; set; }
}

public class JobCardActivityWorkflowActionDto : BaseDtoType<JobCardActivityWorkflowActionDto, Entities.JobCardActivityWorkflowAction>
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
    public List<JobCardActivityWorkflowDto> JobCardActivityWorkflows { get; } = new List<JobCardActivityWorkflowDto>();
}
public class JobCardWorkflowDto : BaseDtoType<JobCardWorkflowDto, Entities.JobCardWorkflow>
{
    public Guid WorkflowId { get; set; }
    public int? WarehouseTypeID { get; set; }
    public string? ProcessTypeCode { get; set; }
    public string TypicalRoleType { get; set; } = null!;
    public int? JobCardTypeId { get; set; }

    public int? FromStatusId { get; set; }
    public int? JobCardWorkflowActionId { get; set; }
    public int? ToStatusId { get; set; }
    public bool RequireApproval { get; set; }
    public bool WriteTransaction { get; set; }
    public int TransactEndPoint { get; set; }
    public bool CanEdit { get; set; }
    public string ExtendedActionTypeHandler { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int SortId { get; set; }    

    [JsonIgnore]
    public JobCardStatusDto? FromStatus { get; set; }
    [JsonIgnore]
    public JobCardTypeDto? NoteType { get; set; }
    [JsonIgnore]
    public JobCardWorkflowActionDto? JobCardWorkflowAction { get; set; }
    [JsonIgnore]
    public JobCardStatusDto? ToStatus { get; set; }
    [JsonIgnore]
    public WarehouseTypeDto? WarehouseType { get; set; }
    [JsonIgnore]
    public WorkflowDto? Workflow { get; set; } = null!;
}
public class JobCardWorkflowActionDto : BaseDtoReferenceType<JobCardWorkflowActionDto, Entities.JobCardWorkflowAction>
{
    [JsonIgnore]
    public IList<JobCardWorkflowDto> JobCardWorkflows { get; set; } = new List<JobCardWorkflowDto>();
}

public class JobCardResolutionType1Dto : BaseDtoType<JobCardResolutionType1Dto, Entities.JobCardResolutionType1>
{
    new public int Id { get; set; }
    public string ResolutionType { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int SortId { get; set; }

    [JsonIgnore]
    public IList<JobCardDto> JobCards { get; } = new List<JobCardDto>();
}

public class JobCardResolutionType2Dto : BaseDtoType<JobCardResolutionType2Dto, Entities.JobCardResolutionType2>
{
    new public int Id { get; set; }
    public string ResolutionType { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int SortId { get; set; }

    [JsonIgnore]
    public IList<JobCardDto> JobCards { get; } = new List<JobCardDto>();
}

public class JobCardResolutionType3Dto : BaseDtoType<JobCardResolutionType3Dto, Entities.JobCardResolutionType3>
{
    new public int Id { get; set; }
    public string ResolutionType { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int SortId { get; set; }

    [JsonIgnore]
    public IList<JobCardDto> JobCards { get; } = new List<JobCardDto>();
}

public class CRMCaseClassificationReporterTypeChannelDto : BaseDtoType<CRMCaseClassificationReporterTypeChannelDto, Entities.CRMCaseClassificationReporterTypeChannel>
{

    public int ReporterTypeId { get; set; }

    public int ChannelId { get; set; }
    [JsonIgnore]
    public CRMCaseChannelDto? Channel { get; set; }
    [JsonIgnore]
    public CRMCaseReporterTypeDto? ReporterType { get; set; }
}

public class CRMCaseClassificationChannelCategoryDto : BaseDtoType<CRMCaseClassificationChannelCategoryDto, Entities.CRMCaseClassificationChannelCategory>
{

    public int ChannelId { get; set; }

    public int CaseCategoryId { get; set; }
    [JsonIgnore]
    public CRMCaseCategoryDto? CaseCategory { get; set; }
    [JsonIgnore]
    public CRMCaseChannelDto? Channel { get; set; }
}

public class CRMCaseClassificationCategoryRequestTypeDto : BaseDtoType<CRMCaseClassificationCategoryRequestTypeDto, Entities.CRMCaseClassificationCategoryRequestType>
{

    public int CaseCategoryId { get; set; }

    public int CaseRequestTypeId { get; set; }

    public bool CreateJobCard { get; set; }

    public int? JobCardTypeId { get; set; }
    [JsonIgnore]
    public CRMCaseCategory? CaseCategory { get; set; }
    [JsonIgnore]
    public CRMCaseRequestType? CaseRequestType { get; set; }
    [JsonIgnore]
    public JobCardType? JobCardType { get; set; }
}


public class CRMCaseReporterTypeDto : BaseDtoType<CRMCaseReporterTypeDto, Entities.CRMCaseReporterType>
{
    new public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int SortId { get; set; }

    [JsonIgnore]
    public IList<CRMCaseClassificationReporterTypeChannelDto> CRMCaseClassificationReporterTypeChannels { get; } = new List<CRMCaseClassificationReporterTypeChannelDto>();
}

public class CRMCaseClassificationDto : BaseDtoType<CRMCaseClassificationDto, Entities.CRMCaseClassification>
{
    public int CaseReporterTypeId { get; set; }

    public int CaseRequestTypeId { get; set; }

    public int CaseCategoryId { get; set; }

    public int CaseChannelId { get; set; }

    public bool CreateJobCard { get; set; }

    public int? JobCardTypeId { get; set; }
    [JsonIgnore]
    public CRMCaseCategoryDto? CaseCategory { get; set; }
    [JsonIgnore]
    public CRMCaseChannelDto? CaseChannel { get; set; }
    [JsonIgnore]
    public CRMCaseReporterTypeDto? CaseReporterType { get; set; }
    [JsonIgnore]
    public CRMCaseRequestTypeDto? CaseRequestType { get; set; }
    [JsonIgnore]
    public JobCardTypeDto? JobCardType { get; set; }
}

public class OrderDto : BaseDtoType<OrderDto, Order>
{
    public Guid Id { get; set; }

    public int RetailerId { get; set; }

    public string? TellerId { get; set; }

    public string? TerminalId { get; set; }

    public string? Comments { get; set; }

    public int? OrderStatusId { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public virtual ICollection<OrderItem> OrderItems { get; } = new List<OrderItem>();

    [JsonIgnore]
    public virtual OrderStatusDto? OrderStatus { get; set; } = null!;
}

public class OrderItemDto : BaseDtoType<OrderItemDto, OrderItem>
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public Guid OrderId { get; set; }

    public int Quantity { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public virtual OrderDto Order { get; set; } = null!;

    [JsonIgnore]
    public virtual ProductDto Product { get; set; } = null!;
}

public class OrderStatusDto: BaseDtoReferenceType<OrderStatusDto, OrderStatus>
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public virtual ICollection<OrderDto> Orders { get; } = new List<OrderDto>();
}

public class StockAuditStatusChangeDto : BaseDtoType<StockAuditStatusChangeDto, Entities.StockAuditStatusChange>
{
    public Guid StockAuditId { get; set; }

    public int StockAuditStatusId { get; set; }

    public string? Note { get; set; }

    public Guid? AssignedToId { get; set; }

    public string? GPSCoOrdinates { get; set; }

    [JsonIgnore]
    public virtual PersonDto? AssignedTo { get; set; }

    [JsonIgnore]
    public virtual StockAuditStatusDto StockAuditStatus { get; set; } = null!;
}

public class StockAuditStatusDto : BaseDtoReferenceType<StockAuditStatusDto, Entities.StockAuditStatus>
{
    [JsonIgnore]
    public virtual ICollection<StockAuditStatusChangeDto> StockAuditStatusChanges { get; } = new List<StockAuditStatusChangeDto>();

    [JsonIgnore]
    public virtual ICollection<StockAuditDto> StockAudits { get; } = new List<StockAuditDto>();
}

public class StockAuditTypeDto : BaseDtoReferenceType<StockAuditTypeDto, Entities.StockAuditType>
{
    public virtual ICollection<StockAuditDto> StockAudits { get; } = new List<StockAuditDto>();
}

public class StockAuditDto : BaseDtoType<StockAuditDto, Entities.StockAudit>
{
    public Guid Id { get; set; }
    public int StockAuditStatusId { get; set; }

    public int StockAuditTypeId { get; set; }

    public string? RetailerId { get; set; }

    public Guid? WarehouseId { get; set; }

    public Guid? CRMTeamId { get; set; }

    public Guid? AssignedToId { get; set; }

    public string? Notes { get; set; }

    [JsonIgnore]
    public virtual PersonDto? AssignedTo { get; set; }

    [JsonIgnore]
    public virtual CRMTeamDto? CRMTeam { get; set; }

    [JsonIgnore]
    public virtual ICollection<StockAuditItemDto> StockAuditItems { get; } = new List<StockAuditItemDto>();

    [JsonIgnore]
    public virtual StockAuditStatusDto? StockAuditStatus { get; set; } = null!;

    [JsonIgnore]
    public virtual StockAuditTypeDto? StockAuditType { get; set; } = null!;

    [JsonIgnore]
    public virtual WarehouseDto? Warehouse { get; set; }
}

public class StockAuditItemDto : BaseDtoType<StockAuditItemDto, Entities.StockAuditItem>
{
    public Guid Id { get; set; }
    public Guid StockAuditId { get; set; }

    public Guid ProductId { get; set; }

    public string? SerialNumber { get; set; }

    public int Quantity { get; set; }

    [JsonIgnore]
    public virtual ProductDto? Product { get; set; } = null!;

    [JsonIgnore]
    public virtual StockAuditDto? StockAudit { get; set; } = null!;
}

public class VehicleFuelDto : BaseDtoType<VehicleFuelDto, Entities.VehicleFuel>
{
    public Guid Id { get; set; }

    public Guid VehicleId { get; set; }

    public DateTimeOffset PurchaseDate { get; set; }

    public TimeSpan PurchaseTime { get; set; }

    public decimal PurchasePrice { get; set; }

    public int FuelTypeId { get; set; }

    public decimal PurchaseQuantity { get; set; }

    public Guid SupplierId { get; set; }

    public string? SupplierOtherName { get; set; }

    public Guid DriverId { get; set; }

    public int VehicleODOReading { get; set; }

    public string? Comments { get; set; }
    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public virtual FuelTypeDto? FuelType { get; set; } = null!;

    [JsonIgnore]
    public virtual CompanyDto? Supplier { get; set; } = null!;
}

public class FuelTypeDto : BaseDtoReferenceType<FuelTypeDto, Entities.FuelType>
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string? Description { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public virtual ICollection<VehicleFuelDto> VehicleFuels { get; } = new List<VehicleFuelDto>();

    [JsonIgnore]
    public virtual ICollection<VehicleDto> Vehicles { get; } = new List<VehicleDto>();
}
public class VehicleDto : BaseDtoType<VehicleDto, Entities.Vehicle>
{
    public Guid Id { get; set; }

    public string Make { get; set; } = null!;

    public string Model { get; set; } = null!;

    public string RegistrationNumber { get; set; } = null!;

    public int FleetTypeId { get; set; }

    public string VINNumber { get; set; } = null!;

    public DateTimeOffset LicenceDiscExpiryDate { get; set; }

    public int FuelTypeId { get; set; }

    public DateTimeOffset PurchaseDate { get; set; }

    public decimal PurchasePrice { get; set; }

    public Guid SupplierId { get; set; }

    public string? SupplierOtherName { get; set; }

    public int VehicleStatusId { get; set; }

    public DateTimeOffset WarrantyExpiryDate { get; set; }

    public string ServiceRequirements { get; set; } = null!;

    public string? Comments { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public bool IsDeleted { get; set; }
    
    [JsonIgnore]
    public virtual FleetTypeDto? FleetType { get; set; } = null!;

    [JsonIgnore]
    public virtual FuelTypeDto? FuelType { get; set; } = null!;

    [JsonIgnore]
    public virtual CompanyDto? Supplier { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<VehicleAllocationDto> VehicleAllocations { get; } = new List<VehicleAllocationDto>();

    [JsonIgnore]
    public virtual ICollection<VehicleRepairDto> VehicleRepairs { get; } = new List<VehicleRepairDto>();
    [JsonIgnore]
    public virtual VehicleStatusDto? VehicleStatus { get; set; } = null!;

    [JsonIgnore]
    public ICollection<VehicleFuelDto> VehicleFuels { get; } = new List<VehicleFuelDto>();
}

public class VehicleStatusDto : BaseDtoReferenceType<VehicleStatusDto, Entities.VehicleStatus>
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string? Description { get; set; }
    public int SortId { get; set; }
    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public virtual ICollection<VehicleDto> Vehicles { get; } = new List<VehicleDto>();
}

public class VehicleRepairDto : BaseDtoType<VehicleRepairDto, Entities.VehicleRepair>
{
    public Guid Id { get; set; }

    public Guid VehicleId { get; set; }

    public DateTimeOffset RepairDate { get; set; }

    public TimeSpan RepairTime { get; set; }

    public decimal RepairCost { get; set; }

    public Guid SupplierId { get; set; }

    public string? SupplierOtherName { get; set; }

    public Guid DriverId { get; set; }

    public int VehicleODOReading { get; set; }

    public string RepairsDone { get; set; } = null!;
    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public PersonDto? Driver { get; set; } = null!;

    [JsonIgnore]
    public VehicleDto? Vehicle { get; set; } = null!;
    [JsonIgnore]
    public CompanyDto? Supplier { get; set; } = null!;
}

public class VehicleAllocationDto : BaseDtoType<VehicleAllocationDto, Entities.VehicleAllocation>
{
    public Guid Id { get; set; }

    public Guid VehicleId { get; set; }

    public Guid RegionId { get; set; }

    public DateTimeOffset AllocationDate { get; set; }
    public TimeSpan? AllocationTime { get; set; }

    public Guid DriverId { get; set; }

    public int VehicleODOReading { get; set; }

    public int FleetTypeId { get; set; }

    public string? Comments { get; set; }
    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
    public bool IsActive { get; set; }

    [JsonIgnore]
    public virtual PersonDto? Driver { get; set; } = null!;

    [JsonIgnore]
    public virtual FleetTypeDto? FleetType { get; set; } = null!;

    [JsonIgnore]
    public virtual RegionDto? Region { get; set; } = null!;

    [JsonIgnore]
    public virtual VehicleDto? Vehicle { get; set; } = null!;
    
    [JsonIgnore]
    public virtual ICollection<VehicleReturnDto> VehicleReturns { get; } = new List<VehicleReturnDto>();
}

public class FleetTypeDto : BaseDtoReferenceType<FleetTypeDto, Entities.FleetType>
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string? Description { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public virtual ICollection<VehicleAllocation> VehicleAllocations { get; } = new List<VehicleAllocation>();

    [JsonIgnore]
    public virtual ICollection<VehicleDto> Vehicles { get; } = new List<VehicleDto>();
}

public class VehicleReturnDto : BaseDtoType<VehicleReturnDto, Entities.VehicleReturn>
{
    public Guid Id { get; set; }

    public Guid AllocationId { get; set; }

    public DateTimeOffset ReturnDate { get; set; }

    public TimeSpan ReturnTime { get; set; }

    public int ODOReturnKm { get; set; }

    public string? Comment { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    [JsonIgnore]
    public virtual VehicleAllocationDto? Allocation { get; set; } = null!;
}