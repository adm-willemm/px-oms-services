using OMS.WMS.Models.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Models;

public class AccountingPeriodDto : BaseDtoType<AccountingPeriodDto, Entities.AccountingPeriod>
{
    public int Year { get; set; }
    public string PeriodNo { get; set; } = null!;
    public DateTimeOffset ClosingDate { get; set; }
    public bool IsClosed { get; set; }

    public List<StockTakeDto> StockTakes { get; } = new List<StockTakeDto>();
}
public class AddressDto : BaseDtoType<AddressDto, Entities.Address>
{
    public int AddressTypeId { get; set; }
    public Guid RegionId { get; set; }
    public string Line1 { get; set; } = null!;
    public string Line2 { get; set; } = null!;
    public string Line3 { get; set; } = null!;
    public string Line4 { get; set; } = null!;
    public string PostalCode { get; set; } = null!;
    public string? City { get; set; }
    public string GPSCoOrdinates { get; set; } = null!;
    public string LinkId { get; set; } = null!;
    
    public RegionDto Region { get; set; } = null!;
    public IList<CompanyAddressDto> CompanyAddresses { get; } = new List<CompanyAddressDto>();
}
public class AddressTypeDto : BaseDtoReferenceType<AddressTypeDto, Entities.AddressType>
{
    public List<CompanyAddressDto> CompanyAddresses { get; } = new List<CompanyAddressDto>();
}
public class ApprovalEvidenceDto : BaseDtoType<ApprovalEvidenceDto, Entities.ApprovalEvidence>
{
    public Guid ApprovalHeaderId { get; set; }
    public Guid ApprovalRequiredAuthId { get; set; }
    public int ApprovalEvidenceStatusId { get; set; }
    public string ActionRequestUrl { get; set; } = null!;
    public string DigitalSignature { get; set; } = null!;
    public string? Note { get; set; }
    
    public IList<ApprovalEvidenceStatusChange> ApprovalEvidenceStatusChanges { get; } = new List<ApprovalEvidenceStatusChange>();
    public IList<JobCardApprovalDto> JobCardApprovals { get; } = new List<JobCardApprovalDto>();
    public IList<StockTakeApprovalDto> StockTakeApprovals { get; } = new List<StockTakeApprovalDto>();
    public IList<StockTicketApprovalDto> StockTicketApprovals { get; } = new List<StockTicketApprovalDto>();
}
public class ApprovalEvidenceStatusDto : BaseDtoReferenceType<ApprovalEvidenceStatusDto, Entities.ApprovalEvidenceStatus>
{
    public List<ApprovalEvidenceStatusChangeDto> ApprovalEvidenceStatusChanges { get; } = new List<ApprovalEvidenceStatusChangeDto>();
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

    public IList<ApprovalEvidenceStatusChangeDto> ApprovalEvidenceStatusChanges { get; } = new List<ApprovalEvidenceStatusChangeDto>();

    public IList<ApprovalRequiredAuthDto> ApprovalRequiredAuths { get; } = new List<ApprovalRequiredAuthDto>();

    public ApprovalTypeDto ApprovalType { get; set; } = null!;

    public JobCardApprovalHeaderDto? JobCardApprovalHeader { get; set; }

    public IList<StockTakeApprovalDto> StockTakeApprovals { get; } = new List<StockTakeApprovalDto>();

    public StockTicketApprovalHeaderDto? StockTicketApprovalHeader { get; set; }

    public Warehouse? Warehouse { get; set; }
}
public class ApprovalRequiredAuthDto : BaseDtoType<ApprovalRequiredAuthDto, Entities.ApprovalRequiredAuth>
{
    public Guid ApprovalHeaderId { get; set; }
    public Guid PersonId { get; set; }
    public int Weight { get; set; }
    public ApprovalHeaderDto ApprovalHeader { get; set; } = null!;

    public PersonDto Person { get; set; } = null!;
}
public class ApprovalTypeDto : BaseDtoReferenceType<ApprovalTypeDto, Entities.ApprovalType>
{
    public List<ApprovalHeaderDto> ApprovalHeaders { get; } = new List<ApprovalHeaderDto>();
}
public class BarcodeDto : BaseDtoType<BarcodeDto, Entities.Barcode>
{
    public int BarcodeTypeId { get; set; }
    public string Value { get; set; } = null!;

    public BarcodeTypeDto BarcodeType { get; set; } = null!;
    public List<DocumentBarcodeDto> DocumentBarcodes { get; } = new List<DocumentBarcodeDto>();
    public List<InventoryBarcodeDto> InventoryBarcodes { get; } = new List<InventoryBarcodeDto>();
    public List<WarehouseBarcodeDto> WarehouseBarcodes { get; } = new List<WarehouseBarcodeDto>();
    public List<WarehouseLocationBarcodeDto> WarehouseLocationBarcodes { get; } = new List<WarehouseLocationBarcodeDto>();
    public List<PhotoDto> Photos { get; } = new List<PhotoDto>();
    public List<ProductDto> Products { get; } = new List<ProductDto>();
}
public class BarcodeTypeDto : BaseDtoReferenceType<BarcodeTypeDto, Entities.BarcodeType>
{
    public List<BarcodeDto> Barcodes { get; } = new List<BarcodeDto>();
}
public class CompanyDto : BaseDtoType<CompanyDto, Entities.Company>
{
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
    public bool IsExported { get; set; }

    public IList<CRMCaseDto> CRMCases { get; } = new List<CRMCaseDto>();
    public IList<CompanyAddressDto> CompanyAddresses { get; } = new List<CompanyAddressDto>();
    public IList<CompanyContactPersonDto> CompanyContactPeople { get; } = new List<CompanyContactPersonDto>();
    public IList<CompanyDocumentDto> CompanyDocuments { get; } = new List<CompanyDocumentDto>();
    public CompanyTypeDto CompanyType { get; set; } = null!;
    public CourierDto? Courier { get; set; }
    public IList<DeviceDto> Devices { get; } = new List<DeviceDto>();
    public CompanyDto? ParentCompany { get; set; }
    public IList<PersonDto> PeopleNavigation { get; } = new List<PersonDto>();
    public RegionDto Region { get; set; } = null!;
    public RetailerProfileDto? RetailerProfile { get; set; }
    public SupplierDto? Supplier { get; set; }
    public IList<WarehouseDto> Warehouses { get; } = new List<WarehouseDto>();
    public IList<ContactDetailDto> ContactDetails { get; } = new List<ContactDetailDto>();
    public IList<PersonDto> People { get; } = new List<PersonDto>();
}
public class CompanyAddressDto : BaseDtoType<CompanyAddressDto, Entities.CompanyAddress>
{
    public Guid CompanyId { get; set; }
    public Guid AddressId { get; set; }
    public int AddressTypeId { get; set; }
    public bool IsPrimary { get; set; }

    public AddressDto Address { get; set; } = null!;
    public AddressTypeDto AddressType { get; set; } = null!;
    public CompanyDto Company { get; set; } = null!;
}
public class CompanyContactPersonDto : BaseDtoType<CompanyContactPersonDto, Entities.CompanyContactPerson>
{
    public Guid CompanyId { get; set; }
    public Guid PersonId { get; set; }
    public int ContactTypeId { get; set; }
    public bool IsPrimary { get; set; }
    
    public virtual CompanyDto Company { get; set; } = null!;
    public virtual ContactTypeDto ContactType { get; set; } = null!;
    public virtual PersonDto Person { get; set; } = null!;
}
public partial class CompanyDocumentDto : BaseDtoType<CompanyDocumentDto, Entities.CompanyDocument>
{
    public Guid CompanyId { get; set; }
    public Guid DocumentId { get; set; }
    public Guid ReferenceNo { get; set; }

    public virtual CompanyDto Company { get; set; } = null!;
    public virtual DocumentDto Document { get; set; } = null!;
}
public partial class CompanyTypeDto : BaseDtoReferenceType<CompanyTypeDto, Entities.CompanyType>
{
    public IList<CompanyDto> Companies { get; } = new List<CompanyDto>();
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
    public IList<PersonContactDetailDto> PersonContactDetails { get; } = new List<PersonContactDetailDto>();
    public IList<CompanyDto> Companies { get; } = new List<CompanyDto>();
}
public class ContactDetailTypeDto : BaseDtoReferenceType<ContactDetailTypeDto, Entities.ContactDetailType> {
    public List<ContactDetailDto> ContactDetails { get; } = new List<ContactDetailDto>();
}
public class ContactTypeDto : BaseDtoReferenceType<ContactTypeDto, Entities.ContactType>
{
    public IList<CompanyContactPersonDto> CompanyContactPeople { get; } = new List<CompanyContactPersonDto>();
}
public class CountryDto : BaseDtoReferenceType<CountryDto, Entities.Country>
{
    public string CultureInfo { get; set; } = null!;
    
    public List<ProvinceDto> Provinces { get; } = new List<ProvinceDto>();
    public List<RegionDto> Regions { get; } = new List<RegionDto>();
}
public class CourierDto : BaseDtoType<CourierDto, Entities.Courier>
{
    public Guid CompanyId { get; set; }
    public bool HasSLA { get; set; }
    
    public CompanyDto Company { get; set; } = null!;
    public IList<CourierDriverDto> CourierDrivers { get; } = new List<CourierDriverDto>();
}
public class CourierDriverDto : BaseDtoType<CourierDriverDto, Entities.CourierDriver>
{
    public Guid CourierId { get; set; }
    public Guid PersonId { get; set; }

    public string IdCardScan { get; set; } = null!;
    public string VehicleLicenseScan { get; set; } = null!;
    public string CellNumber { get; set; } = null!;
    public bool HasFlags { get; set; }

    public CourierDto Courier { get; set; } = null!;
    public PersonDto Person { get; set; } = null!;
}
public class CRMCaseDto : BaseDtoType<CRMCaseDto, Entities.CRMCase>
{
    public int CRMServiceTypeId { get; set; }
    public int CRMRequestTypeId { get; set; }
    public int? CRMCaseCategoryId { get; set; }
    public int? CRMServiceCaseItemId { get; set; }
    public int CRMCaseStatusId { get; set; }
    public Guid? CompanyId { get; set; }
    public string ReferenceNo { get; set; } = null!;
    public string Description { get; set; } = null!;
    public Guid? ReferenceCRMCaseId { get; set; }
    public int CurrentStatusId { get; set; }
    public double MTTRES { get; set; }
    public double MTTRSLV { get; set; }
    public double MTTCLS { get; set; }
    public double MTTVRFY { get; set; }

    public CRMCaseAssignedToTeamDto? CRMCaseAssignedToTeam { get; set; }
    public CRMCaseAssignedToUserDto? CRMCaseAssignedToUser { get; set; }
    public CRMCaseCategoryDto? CRMCaseCategory { get; set; }
    public IList<CRMCaseDocumentDto> CRMCaseDocuments { get; } = new List<CRMCaseDocumentDto>();
    public IList<CRMCaseNoteDto> CRMCaseNotes { get; } = new List<CRMCaseNoteDto>();
    public CRMCaseStatusDto CRMCaseStatus { get; set; } = null!;
    public IList<CRMCaseStatusChangeDto> CRMCaseStatusChanges { get; } = new List<CRMCaseStatusChangeDto>();
    public CRMRequestTypeDto CRMRequestType { get; set; } = null!;
    public CRMServiceCaseItemDto? CRMServiceCaseItem { get; set; }
    public CRMServiceTypeDto CRMServiceType { get; set; } = null!;
    public CompanyDto? Company { get; set; }
    public IList<JobCardDto> JobCards { get; } = new List<JobCardDto>();
}
public class CRMCaseAssignedToTeamDto
{
    public Guid CRMCaseId { get; set; }
    public Guid CRMTeamId { get; set; }

    public CRMCaseDto CRMCase { get; set; } = null!;
    public CRMTeamDto CRMTeam { get; set; } = null!;
}
public class CRMCaseAssignedToUserDto
{
    public Guid CRMCaseId { get; set; }
    public Guid PersonId { get; set; }

    public CRMCaseDto CRMCase { get; set; } = null!;
    public PersonDto Person { get; set; } = null!;
}
public class CRMCaseCategoryDto : BaseDtoReferenceType<CRMCaseCategoryDto, Entities.CRMCaseCategory>
{
    public IList<CRMCaseDto> CRMCases { get; } = new List<CRMCaseDto>();
    public IList<CRMTypeRequestCategoryItemMapDto> CRMTypeRequestCategoryItemMaps { get; } = new List<CRMTypeRequestCategoryItemMapDto>();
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
public class CRMCaseStatusDto : BaseDtoReferenceType<CRMCaseStatusDto, Entities.CRMCaseStatus>
{
    public List<CRMCaseStatusChangeDto> CRMCaseStatusChanges { get; } = new List<CRMCaseStatusChangeDto>();
    public List<CRMCaseDto> CRMCases { get; } = new List<CRMCaseDto>();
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
public class CRMRequestTypeDto : BaseDtoReferenceType<CRMRequestTypeDto, Entities.CRMRequestType>
{
    public IList<CRMCaseDto> CRMCases { get; } = new List<CRMCaseDto>();
    public IList<CRMTypeRequestCategoryItemMapDto> CRMTypeRequestCategoryItemMaps { get; } = new List<CRMTypeRequestCategoryItemMapDto>();
}
public class CRMServiceCaseItemDto : BaseDtoType<CRMServiceCaseItemDto, Entities.CRMServiceCaseItem>
{
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int SortId { get; set; }

    public IList<CRMCaseDto> CRMCases { get; } = new List<CRMCaseDto>();
    public IList<CRMTypeRequestCategoryItemMapDto> CRMTypeRequestCategoryItemMaps { get; } = new List<CRMTypeRequestCategoryItemMapDto>();
}
public class CRMServiceCaseTypeDto : BaseDtoReferenceType<CRMServiceCaseTypeDto, Entities.CRMServiceCaseType>
{
}
public class CRMServiceTypeDto : BaseDtoReferenceType<CRMServiceTypeDto, Entities.CRMServiceType>
{
    public IList<CRMCaseDto> CRMCases { get; } = new List<CRMCaseDto>();
    public IList<CRMTypeRequestCategoryItemMapDto> CRMTypeRequestCategoryItemMaps { get; } = new List<CRMTypeRequestCategoryItemMapDto>();
}
public class CRMTeamDto : BaseDtoType<CRMTeamDto, Entities.CRMTeam>
{
    public string? Description { get; set; }

    public List<CRMCaseDto> AssignedCases { get; } = new List<CRMCaseDto>();
    public List<UserDto> TeamMembers { get; } = new List<UserDto>();
}
public class CRMTypeRequestCategoryItemMapDto : BaseDtoReferenceType<CRMTypeRequestCategoryItemMapDto, Entities.CRMTypeRequestCategoryItemMap>
{
    public int? CRMServiceTypeId { get; set; }
    public int? CRMRequestTypeId { get; set; }
    public int? CRMCaseCategoryId { get; set; }
    public int? CRMServiceCaseItemId { get; set; }

    public CRMCaseCategoryDto? CRMCaseCategory { get; set; }
    public CRMRequestTypeDto? CRMRequestType { get; set; }
    public CRMServiceCaseItemDto? CRMServiceCaseItem { get; set; }
    public CRMServiceTypeDto? CRMServiceType { get; set; }
}
public class CURR_ACTIVE_USERDto : BaseDtoType<CURR_ACTIVE_USERDto, Entities.CURR_ACTIVE_USER>
{
    public string? User_UserId { get; set; }
    public string? User_LastName { get; set; }
    public string? User_FirstName { get; set; }
    public string? User_Team { get; set; }
    public string? User_Profile { get; set; }
    public string? User_EmailAddress { get; set; }
    public string? User_Resource { get; set; }
    public string? user_EmployeeCode { get; set; }
    public string? user_WarehouseCode { get; set; }
    public string? Count { get; set; }
}
public class CURR_PROFILE_MATRIXDto : BaseDtoType<CURR_PROFILE_MATRIXDto, Entities.CURR_PROFILE_MATRIX>
{
    public string Profiles { get; set; } = null!;
    public string Application_Form { get; set; } = null!;
    public string Bank { get; set; } = null!;
    public string Bank_Details { get; set; } = null!;
    public string Branch { get; set; } = null!;
    public string Cases { get; set; } = null!;
    public string Communication { get; set; } = null!;
    public string Company { get; set; } = null!;
    public string Distribution_List { get; set; } = null!;
    public string Forms { get; set; } = null!;
    public string Lead { get; set; } = null!;
    public string Magisterial_District { get; set; } = null!;
    public string Opportunity { get; set; } = null!;
    public string Person { get; set; } = null!;
    public string Product_Summary { get; set; } = null!;
    public string Sales_Call_Cycle { get; set; } = null!;
    public string Survey { get; set; } = null!;
    public string Teller { get; set; } = null!;
    public string Terminal { get; set; } = null!;
    public string Ticket_Validation { get; set; } = null!;
}
public class DesignationDto : BaseDtoReferenceType<DesignationDto, Entities.Designation>
{
    public IList<Person> People { get; } = new List<Person>();
}
public class DeviceDto : BaseDtoType<DeviceDto, Entities.Device>
{
    public Guid CompanyId { get; set; }
    public int DeviceStatusId { get; set; }
    public int DeviceTypeId { get; set; }
    public string SerialNo { get; set; } = null!;
    public string Make { get; set; } = null!;
    public string Model { get; set; } = null!;
    public string IMEI_1 { get; set; } = null!;
    public string IMEI_2 { get; set; } = null!;
    public string PlatformVersion { get; set; } = null!;

    public CompanyDto Company { get; set; } = null!;
    public DeviceStatusDto DeviceStatus { get; set; } = null!;
    public DeviceTypeDto DeviceType { get; set; } = null!;
    public IList<DeviceUserDto> DeviceUsers { get; } = new List<DeviceUserDto>();
}
public class DeviceStatusDto : BaseDtoReferenceType<DeviceStatusDto, Entities.DeviceStatus>
{
    public IList<DeviceUserDto> DeviceUsers { get; } = new List<DeviceUserDto>();
    public List<DeviceDto> Devices { get; } = new List<DeviceDto>();
}
public class DeviceTypeDto : BaseDtoReferenceType<DeviceTypeDto, Entities.DeviceType>
{
    public IList<DeviceDto> Devices { get; } = new List<DeviceDto>();
}
public class DeviceUserDto : BaseDtoReferenceType<DeviceUserDto, Entities.DeviceUser>
{
    public Guid DeviceId { get; set; }
    public Guid PersonId { get; set; }
    public int DeviceStatusId { get; set; }

    public DeviceDto Device { get; set; } = null!;
    public DeviceStatusDto DeviceStatus { get; set; } = null!;
    public PersonDto Person { get; set; } = null!;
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
    public int DocumentCategoryId { get; set; }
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

    public IList<CRMCaseDocumentDto> CRMCaseDocuments { get; } = new List<CRMCaseDocumentDto>();
    public IList<CompanyDocumentDto> CompanyDocuments { get; } = new List<CompanyDocumentDto>();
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
    public List<DocumentDto> Documents { get; } = new List<DocumentDto>();
}
public class DocumentTypeDto : BaseDtoReferenceType<DocumentTypeDto, Entities.DocumentType>
{
    public List<DocumentDto> Documents { get; } = new List<DocumentDto>();
}
public class EventTypeDto : BaseDtoReferenceType<EventTypeDto, Entities.EventType>
{
    public List<WarehouseNotificationDto> WarehouseNotifications { get; } = new List<WarehouseNotificationDto>();
}
public class FinancialClassDto : BaseDtoReferenceType<FinancialClassDto, Entities.FinancialClass>
{
    public IList<RetailerProfileDto> RetailerProfiles { get; } = new List<RetailerProfileDto>();
}
public class GenderDto : BaseDtoReferenceType<GenderDto, Entities.Gender>
{
    public IList<PersonDto> People { get; } = new List<PersonDto>();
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
    public InventoryStatusDto InventoryStatus { get; set; } = null!;
    public IList<InventoryWarehouseLocationDto> InventoryWarehouseLocations { get; } = new List<InventoryWarehouseLocationDto>();
    public IList<InventoryDto> InverseParent { get; } = new List<InventoryDto>();
    public InventoryDto? Parent { get; set; }
    public ProductDto Product { get; set; } = null!;
    public IList<RetailerTerminalDto> RetailerTerminals { get; } = new List<RetailerTerminalDto>();
    public IList<StockAdjustmentItemDto> StockAdjustmentItems { get; } = new List<StockAdjustmentItemDto>();
    public IList<StockTakeItemDto> StockTakeItems { get; } = new List<StockTakeItemDto>();
    public IList<StockTicketItemDto> StockTicketItems { get; } = new List<StockTicketItemDto>();
    public UOMDto UOM { get; set; } = null!;
    public WarehouseDto Warehouse { get; set; } = null!;
    public WarehouseLocationDto WarehouseLocation { get; set; } = null!;
    public IList<PhotoDto> Photos { get; } = new List<PhotoDto>();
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
    public List<InventoryDto> Inventories { get; } = new List<InventoryDto>();
}
public class InventoryWarehouseLocationDto : BaseDtoType<InventoryWarehouseLocationDto, Entities.InventoryWarehouseLocation>
{
    public Guid InventoryId { get; set; }
    public Guid WarehouseLocationId { get; set; }
    public int Qty { get; set; }

    public InventoryDto Inventory { get; set; } = null!;
    public WarehouseLocationDto WarehouseLocation { get; set; } = null!;
}
public partial class ITCRiskTypeDto : BaseDtoReferenceType<ITCRiskTypeDto, Entities.ITCRiskType>
{
}
public class JobCardDto : BaseDtoType<JobCardDto, Entities.JobCard>
{
    public Guid CRMCaseId { get; set; }
    public int JobCardTypeId { get; set; }
    public int CurrentStatusId { get; set; }
    public Guid? AssignedToId { get; set; }

    public CRMCaseDto CRMCase { get; set; } = null!;
    public JobCardStatusDto CurrentStatus { get; set; } = null!;
    public IList<JobCardApprovalDto> JobCardApprovals { get; } = new List<JobCardApprovalDto>();
    public JobCardCaseDetailDto? JobCardCaseDetail { get; set; }
    public IList<JobCardOperatingTimeDto> JobCardOperatingTimes { get; } = new List<JobCardOperatingTimeDto>();
    public IList<JobCardStatusChangeDto> JobCardStatusChanges { get; } = new List<JobCardStatusChangeDto>();
    public JobCardTypeDto JobCardType { get; set; } = null!;
    public IList<QuestionnaireResponseDto> QuestionnaireResponses { get; } = new List<QuestionnaireResponseDto>();
    public IList<PhotoDto> Photos { get; } = new List<PhotoDto>();
    public IList<StockTicketDto> StockTickets { get; } = new List<StockTicketDto>();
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

    public ApprovalHeader ApprovalHeader { get; set; } = null!;
    public List<JobCardApprovalDto> JobCardApprovals { get; } = new List<JobCardApprovalDto>();
}
public class JobCardCaseDetailDto
{
    public Guid JobCardId { get; set; }
    public string SalesRegionName { get; set; } = null!;
    public string? TeamName { get; set; }
    public string RetailerId { get; set; } = null!;
    public string RetailerName { get; set; } = null!;
    public string StoreManagerName { get; set; } = null!;
    public string RetailerContactNumber { get; set; } = null!;
    public string RetailerContactPerson { get; set; } = null!;
    public string ProblemShortDescription { get; set; } = null!;
    public int? ProblemTypeId { get; set; }
    public string ProblemDescription { get; set; } = null!;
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
    public List<JobCardOperatingTimeDto> JobCardOperatingTimes { get; } = new List<JobCardOperatingTimeDto>();
    public List<JobCardStatusChangeDto> JobCardStatusChanges { get; } = new List<JobCardStatusChangeDto>();
    public List<JobCardDto> JobCards { get; } = new List<JobCardDto>();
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
    public List<JobCardDto> JobCards { get; } = new List<JobCardDto>();
    public List<QuestionnaireDto> Questionnaires { get; } = new List<QuestionnaireDto>();
}
public partial class LanguageDto : BaseDtoReferenceType<LanguageDto, Entities.Language>
{
}
public class ManufacturerDto : BaseDtoType<ManufacturerDto, Entities.Manufacturer>
{
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;

    public IList<ProductDto> Products { get; } = new List<ProductDto>();
}
public class MobileWarehouseDto : BaseDtoType<MobileWarehouseDto, Entities.MobileWarehouse>
{
    public Guid WarehouseId { get; set; }
    public Guid PersonId { get; set; }
    public int VehicelTypeId { get; set; }
    public string MakeModel { get; set; } = null!;
    public string RegistrationNo { get; set; } = null!;

    public PersonDto Person { get; set; } = null!;
    public VehicleTypeDto VehicelType { get; set; } = null!;
    public WarehouseDto Warehouse { get; set; } = null!;
}
public partial class PaymentMethodDto : BaseDtoReferenceType<PaymentMethodDto, Entities.PaymentMethod>
{
}
public partial class PersonDto : BaseDtoType<PersonDto, Entities.Person>
{
    public Guid CompanyId { get; set; }
    public int TitleId { get; set; }
    public int GenderId { get; set; }
    public int DesignationId { get; set; }
    public string FirstName { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public string OtherName { get; set; } = null!;
    public DateTime? DOB { get; set; }
    public string IDNumber { get; set; } = null!;
    public string PassportNumber { get; set; } = null!;
    public string EmployeeNumber { get; set; } = null!;
    public string Department { get; set; } = null!;

    public IList<ApprovalRequiredAuthDto> ApprovalRequiredAuths { get; } = new List<ApprovalRequiredAuthDto>();
    public IList<CRMCaseAssignedToUserDto> CRMCaseAssignedToUsers { get; } = new List<CRMCaseAssignedToUserDto>();
    public IList<CRMCaseStatusChangeDto> CRMCaseStatusChanges { get; } = new List<CRMCaseStatusChangeDto>();
    public CompanyDto Company { get; set; } = null!;
    public IList<CompanyContactPersonDto> CompanyContactPeople { get; } = new List<CompanyContactPersonDto>();
    public IList<CourierDriverDto> CourierDrivers { get; } = new List<CourierDriverDto>();
    public DesignationDto Designation { get; set; } = null!;
    public IList<DeviceUserDto> DeviceUsers { get; } = new List<DeviceUserDto>();
    public GenderDto Gender { get; set; } = null!;
    public IList<MobileWarehouseDto> MobileWarehouses { get; } = new List<MobileWarehouseDto>();
    public IList<PersonContactDetailDto> PersonContactDetails { get; } = new List<PersonContactDetailDto>();
    public TitleDto Title { get; set; } = null!;
    public UserDto? User { get; set; }
    public IList<CRMTeamDto> CRMTeams { get; } = new List<CRMTeamDto>();
    public IList<CompanyDto> Companies { get; } = new List<CompanyDto>();
}
public partial class PersonContactDetailDto : BaseDtoType<PersonContactDetailDto, Entities.PersonContactDetail>
{
    public Guid PersonId { get; set; }
    public Guid ContactDetailId { get; set; }
    public bool IsPrimary { get; set; }

    public ContactDetailDto ContactDetail { get; set; } = null!;
    public PersonDto Person { get; set; } = null!;
}
public class PhotoDto : BaseDtoType<PhotoDto, Entities.Photo>
{
    public string FileName { get; set; } = null!;
    public string ServerPath { get; set; } = null!;
    public string HashId { get; set; } = null!;
    public string MimeType { get; set; } = null!;

    public List<PhotoTagDto> PhotoTags { get; } = new List<PhotoTagDto>();
    public List<BarcodeDto> Barcodes { get; } = new List<BarcodeDto>();
    public List<InventoryDto> Inventories { get; } = new List<InventoryDto>();
    public List<JobCardDto> JobCards { get; } = new List<JobCardDto>();
    public List<ProductDto> Products { get; } = new List<ProductDto>();
    public List<StockTicketDto> StockTickets { get; } = new List<StockTicketDto>();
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
    public string CurrencyCode { get; set; } = null!;
    public bool EnforceUniqueness { get; set; }
    public bool IsDiscontinued { get; set; }

    public IList<InventoryDto> Inventories { get; } = new List<InventoryDto>();
    public ManufacturerDto? Manufacturer { get; set; }
    public ProductCategoryDto ProductCategory { get; set; } = null!;
    public ProductClassDto ProductClass { get; set; } = null!;
    public ProductStatusDto ProductStatus { get; set; } = null!;
    public ProductTypeDto ProductType { get; set; } = null!;
    public SupplierDto Supplier { get; set; } = null!;
    public IList<BarcodeDto> Barcodes { get; } = new List<BarcodeDto>();
    public IList<PhotoDto> Photos { get; } = new List<PhotoDto>();
}
public class ProductCategoryDto : BaseDtoReferenceType<ProductCategoryDto, Entities.ProductCategory>
{
    public List<ProductDto> Products { get; } = new List<ProductDto>();
}
public class ProductClassDto : BaseDtoReferenceType<ProductClassDto, Entities.ProductClass>
{
    public List<ProductDto> Products { get; } = new List<ProductDto>();
}
public class ProductStatusDto : BaseDtoReferenceType<ProductStatusDto, Entities.ProductStatus>
{
    public List<ProductDto> Products { get; } = new List<ProductDto>();
}
public partial class ProductTypeDto : BaseDtoReferenceType<ProductTypeDto, Entities.ProductType>
{
    public IList<ProductDto> Products { get; } = new List<ProductDto>();
}
public class ProvinceDto : BaseDtoReferenceType<ProvinceDto, Entities.Province>
{
    public int CountryId { get; set; }

    public CountryDto Country { get; set; } = null!;
    public List<RegionDto> Regions { get; } = new List<RegionDto>();
    public IList<SuburbDto> Suburbs { get; } = new List<SuburbDto>();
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
    public List<PushNotificationDto> PushNotifications { get; } = new List<PushNotificationDto>();
}
public class QuestionDto : BaseDtoType<QuestionDto, Entities.Question>
{
    public Guid QuestionnaireId { get; set; }
    public int QuestionSectionId { get; set; }
    public string Description { get; set; } = null!;
    public int SortId { get; set; }

    public List<QuestionResponseDto> QuestionResponses { get; } = new List<QuestionResponseDto>();
    public QuestionSectionDto QuestionSection { get; set; } = null!;
    public QuestionnaireDto Questionnaire { get; set; } = null!;
}
public class QuestionnaireDto : BaseDtoType<QuestionnaireDto, Entities.Questionnaire>
{
    public int JobCardTypeId { get; set; }
    public string Description { get; set; } = null!;

    public JobCardTypeDto JobCardType { get; set; } = null!;
    public List<QuestionSectionDto> QuestionSections { get; } = new List<QuestionSectionDto>();
    public List<QuestionnaireResponseDto> QuestionnaireResponses { get; } = new List<QuestionnaireResponseDto>();
    public List<QuestionDto> Questions { get; } = new List<QuestionDto>();
}
public class QuestionnaireResponseDto
{
    public Guid QuestionnaireId { get; set; }
    public string Description { get; set; } = null!;
    public Guid OwnedBy { get; set; }
    public DateTimeOffset ExpiryDate { get; set; }

    public List<QuestionResponseDto> QuestionResponses { get; } = new List<QuestionResponseDto>();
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

    public QuestionDto Question { get; set; } = null!;
    public QuestionnaireResponseDto QuestionnaireResponse { get; set; } = null!;
}
public class QuestionSectionDto : BaseDtoReferenceType<QuestionSectionDto, Entities.QuestionSection>
{
    public Guid QuestionnaireId { get; set; }

    public QuestionnaireDto Questionnaire { get; set; } = null!;

    public List<QuestionDto> Questions { get; } = new List<QuestionDto>();
}
public class RegionDto : BaseDtoType<RegionDto, Entities.Region>
{
    public int CountryId { get; set; }
    public int ProvinceId { get; set; }
    public string? SubDistrict { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int SortId { get; set; }

    public IList<AddressDto> Addresses { get; } = new List<AddressDto>();
    public IList<CompanyDto> Companies { get; } = new List<CompanyDto>();
    public CountryDto Country { get; set; } = null!;
    public ProvinceDto Province { get; set; } = null!;
    public IList<WarehouseDto> Warehouses { get; } = new List<WarehouseDto>();
    public IList<SuburbDto> Suburbs { get; } = new List<SuburbDto>();
}
public class RetailerDto : BaseDtoType<RetailerDto, Entities.Retailer>
{
    public Guid? ParentRetailerId { get; set; }
    public string RetailerId { get; set; } = null!;
    public string? Code { get; set; }
    public string RetailerName { get; set; } = null!;
    public string TradingAs { get; set; } = null!;
    public Guid? RegionId { get; set; }
    public int? CompanyTypeId { get; set; }
    public int? PaymentTypeId { get; set; }
    public int? StoreTypeId { get; set; }
    public int? FinancialClassId { get; set; }
    public int? RetailerTypeId { get; set; }
    public int? RetailerStatusId { get; set; }
    public Guid? BillToRetailerId { get; set; }
    public string CKRegNo { get; set; } = null!;
    public string? RefCompanyId { get; set; }

    public IList<RetailerDto> InverseParentRetailer { get; } = new List<RetailerDto>();
    public RetailerDto? ParentRetailer { get; set; }
    public RetailerInfoDto? RetailerInfo { get; set; }
}
public class RetailerInfoDto
{
    public Guid RetailerId { get; set; }
    public string StoreType { get; set; } = null!;
    public string CashingType { get; set; } = null!;
    public string CommissionClass { get; set; } = null!;
    public string B2BChannelId { get; set; } = null!;
    public string BusinessCategory { get; set; } = null!;
    public DateTimeOffset? ContractExpiryDate { get; set; }
    public string? ChainStoreNumber { get; set; }
    public bool IsAutoCash { get; set; }
    public bool IsVatRegistered { get; set; }
    public string VatRegNumber { get; set; } = null!;
    public string TaxName { get; set; } = null!;
    public string OnlineType { get; set; } = null!;
    public string ITCRiskType { get; set; } = null!;
    public double ITCRiskScore { get; set; }
    public string LibraryDir { get; set; } = null!;
    public string ApprovedBy { get; set; } = null!;
    public string MerchantId { get; set; } = null!;
    public string? HeadOfficeCompId { get; set; }
    public string OnlinePriv { get; set; } = null!;
    public string MagisterialDistrict { get; set; } = null!;
    public string? APPC { get; set; }
    public int RouteNumber { get; set; }
    public string? SequenceNumber { get; set; }
    public string? GroupNo { get; set; }
    public string? SalesClass { get; set; }
    public string DepositAmount { get; set; } = null!;
    public DateTime? DepositPaid { get; set; }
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
    public int? ParticipateCodeOfPract { get; set; }
    public string? DDRID { get; set; }
    public string? NonVAT { get; set; }
    public string? BBBEECertificate { get; set; }
    public string? BBBEEAffidavit { get; set; }
    public string? EvoClientId { get; set; }
    public string? EvoIntegrated { get; set; }
    public RetailerDto Retailer { get; set; } = null!;
}
public class RetailerNoteDto : BaseDtoType<RetailerNoteDto, Entities.RetailerNote>
{
    public Guid RetailerId { get; set; }
    public string Description { get; set; } = null!;

    public RetailerProfileDto Retailer { get; set; } = null!;
}
public partial class RetailerProfileDto : BaseDtoType<RetailerProfileDto, Entities.RetailerProfile>
{
    public Guid CompanyId { get; set; }
    public int RetailerStatusId { get; set; }
    public int RetailerTypeId { get; set; }
    public string RetailerId { get; set; } = null!;
    public string OnlineType { get; set; } = null!;
    public string OnlinePriv { get; set; } = null!;
    public string ITCRiskType { get; set; } = null!;
    public double ITCRiskScore { get; set; }
    public string DepositAmount { get; set; } = null!;
    public DateTime? DepositPaid { get; set; }
    public string? DDRID { get; set; }
    public int RouteNumber { get; set; }
    public bool IsAutoCash { get; set; }
    public DateTimeOffset? ContractExpiryDate { get; set; }
    public string CommissionClass { get; set; } = null!;
    public string CashingType { get; set; } = null!;
    public int? StoreTypeId { get; set; }
    public string StoreType { get; set; } = null!;
    public string B2BChannelId { get; set; } = null!;
    public string ApprovedBy { get; set; } = null!;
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

    public CompanyDto Company { get; set; } = null!;
    public FinancialClassDto? FinancialClass { get; set; }
    public IList<RetailerNoteDto> RetailerNotes { get; } = new List<RetailerNoteDto>();
    public RetailerStatusDto RetailerStatus { get; set; } = null!;
    public IList<RetailerTellerDto> RetailerTellers { get; } = new List<RetailerTellerDto>();
    public IList<RetailerTerminalDto> RetailerTerminals { get; } = new List<RetailerTerminalDto>();
    public RetailerTypeDto RetailerType { get; set; } = null!;
    public StoreTypeDto? StoreTypeNavigation { get; set; }
}
public class RetailerStatusDto : BaseDtoReferenceType<RetailerStatusDto, Entities.RetailerStatus>
{
    public List<RetailerProfileDto> Retailers { get; } = new List<RetailerProfileDto>();
}
public class RetailerTellerDto : BaseDtoType<RetailerTellerDto, Entities.RetailerTeller>
{
    public Guid RetailerId { get; set; }
    public string TellerNumber { get; set; } = null!;
    public string TellerType { get; set; } = null!;
    public string TemplateName { get; set; } = null!;
    public string DefaultLangCode { get; set; } = null!;
    public string FinancialClass { get; set; } = null!;
    public bool IsSST { get; set; }

    public RetailerProfileDto RetailerProfile { get; set; } = null!;
}
public class RetailerTerminalDto : BaseDtoType<RetailerTerminalDto, Entities.RetailerTerminal>
{
    public Guid RetailerId { get; set; }
    public Guid InventoryId { get; set; }
    public int TerminalTypeId { get; set; }
    public Guid? RetailerTellerId { get; set; }
    public string TerminalNumber { get; set; } = null!;
    public string TemplateName { get; set; } = null!;
    public string FinancialClass { get; set; } = null!;
    public string CommisionClass { get; set; } = null!;
    public DateTimeOffset? ActivationDate { get; set; }

    public InventoryDto Inventory { get; set; } = null!;
    public RetailerProfileDto Retailer { get; set; } = null!;
    public TerminalTypeDto TerminalType { get; set; } = null!;
}
public partial class RetailerTypeDto : BaseDtoReferenceType<RetailerTypeDto, Entities.RetailerType>
{
    public IList<RetailerProfileDto> RetailerProfiles { get; } = new List<RetailerProfileDto>();
}
public class StockAdjustmentHeaderDto : BaseDtoType<StockAdjustmentHeaderDto, Entities.StockAdjustmentHeader>
{
    public Guid WarehouseId { get; set; }
    public int StockAdjustmentReasonId { get; set; }

    public List<StockAdjustmentItemDto> StockAdjustmentItems { get; } = new List<StockAdjustmentItemDto>();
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
    public List<StockAdjustmentHeaderDto> StockAdjustmentHeaders { get; } = new List<StockAdjustmentHeaderDto>();
}
public class StockTakeDto : BaseDtoType<StockTakeDto, Entities.StockTake>
{
    public Guid AccountingPeriodId { get; set; }
    public Guid WarehouseId { get; set; }
    public int StockTakeStatusId { get; set; }
    public string Description { get; set; } = null!;

    public AccountingPeriodDto AccountingPeriod { get; set; } = null!;
    public List<StockTakeApprovalDto> StockTakeApprovals { get; } = new List<StockTakeApprovalDto>();
    public List<StockTakeItemDto> StockTakeItems { get; } = new List<StockTakeItemDto>();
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
    public List<StockTakeItemDto> StockTakeItems { get; } = new List<StockTakeItemDto>();
}
public class StockTakeStatusDto : BaseDtoReferenceType<StockTakeStatusDto, Entities.StockTakeStatus>
{
    public List<StockTakeDto> StockTakes { get; } = new List<StockTakeDto>();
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

    public WarehouseDto FromWarehouse { get; set; } = null!;
    public WarehouseDto ToWarehouse { get; set; } = null!;
    public List<StockTicketApprovalDto> StockTicketApprovals { get; } = new List<StockTicketApprovalDto>();
    public List<StockTicketItemDto> StockTicketItems { get; } = new List<StockTicketItemDto>();
    public StockTicketStatusDto StockTicketStatus { get; set; } = null!;
    public List<StockTicketStatusChangeDto> StockTicketStatusChanges { get; } = new List<StockTicketStatusChangeDto>();
    public StockTicketTypeDto StockTicketType { get; set; } = null!;
    public List<StockTransactionDto> StockTransactions { get; } = new List<StockTransactionDto>();
    public List<JobCardDto> JobCards { get; } = new List<JobCardDto>();
    public List<PhotoDto> Photos { get; } = new List<PhotoDto>();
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

    public ApprovalHeader ApprovalHeader { get; set; } = null!;
    public List<StockTicketApprovalDto> StockTicketApprovals { get; } = new List<StockTicketApprovalDto>();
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

    public InventoryDto? Inventory { get; set; }
    public ProductDto Product { get; set; } = null!;
    public StockTicketDto StockTicket { get; set; } = null!;
}
public class StockTicketItemStatusDto : BaseDtoReferenceType<StockTicketItemStatusDto, Entities.StockTicketItemStatus>
{
    public int StockTicketTypeId { get; set; }

    public List<StockTicketItemDto> StockTicketItems { get; } = new List<StockTicketItemDto>();
}
public class StockTicketStatusDto : BaseDtoReferenceType<StockTicketStatusDto, Entities.StockTicketStatus>
{
    public int StockTicketTypeId { get; set; }
    
    public List<StockTicketStatusChangeDto> StockTicketStatusChanges { get; } = new List<StockTicketStatusChangeDto>();
    public StockTicketTypeDto StockTicketType { get; set; } = null!;
    //public List<StockTicketWorkflowDto> StockTicketWorkflowFromStatuses { get; } = new List<StockTicketWorkflowDto>();
    //public List<StockTicketWorkflowDto> StockTicketWorkflowToStatuses { get; } = new List<StockTicketWorkflowDto>();
    public List<StockTicketDto> StockTickets { get; } = new List<StockTicketDto>();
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
    public List<StockTicketApprovalHeaderDto> StockTicketApprovalHeaders { get; } = new List<StockTicketApprovalHeaderDto>();
    public List<StockTicketStatusDto> StockTicketStatuses { get; } = new List<StockTicketStatusDto>();
    public List<StockTicketWorkflowDto> StockTicketWorkflows { get; } = new List<StockTicketWorkflowDto>();
    public List<StockTicketDto> StockTickets { get; } = new List<StockTicketDto>();
}
public class StockTicketWorkflowDto : BaseDtoType<StockTicketWorkflowDto, Entities.StockTicketWorkflow>
{
    public Guid WorkflowId { get; set; }
    public Guid? WarehouseId { get; set; }
    public int StockTicketTypeId { get; set; }
    public string StepName { get; set; } = null!;
    public int FromStatusId { get; set; }
    public string Action { get; set; } = null!;
    public int ToStatusId { get; set; }
    public bool RequireApproval { get; set; }

    public StockTicketStatusDto FromStatus { get; set; } = null!;
    public StockTicketTypeDto StockTicketType { get; set; } = null!;
    public StockTicketStatusDto ToStatus { get; set; } = null!;
    public WarehouseDto? Warehouse { get; set; }
    public WorkflowDto Workflow { get; set; } = null!;
}
public class StockTransactionDto : BaseDtoType<StockTransactionDto, Entities.StockTransaction>
{
    public Guid StockTicketId { get; set; }
    public Guid WareHouseId { get; set; }
    public int Quantity { get; set; }
    public int Movement { get; set; }

    public StockTicketDto StockTicket { get; set; } = null!;
    public WarehouseDto WareHouse { get; set; } = null!;
}
public partial class StoreTypeDto : BaseDtoReferenceType<StoreTypeDto, Entities.StoreType>
{
    public IList<RetailerProfileDto> RetailerProfiles { get; } = new List<RetailerProfileDto>();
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

    public CompanyDto Company { get; set; } = null!;
    public IList<ProductDto> Products { get; } = new List<ProductDto>();
}
public partial class TerminalTypeDto : BaseDtoReferenceType<TerminalTypeDto, Entities.TerminalType>
{
    public IList<RetailerTerminalDto> RetailerTerminals { get; } = new List<RetailerTerminalDto>();
}
public partial class TitleDto : BaseDtoReferenceType<TitleDto, Entities.Title>
{
    public IList<PersonDto> People { get; } = new List<PersonDto>();
}
public class UOMDto : BaseDtoReferenceType<UOMDto, Entities.UOM>
{
    public int UOMCategoryId { get; set; }
    public List<InventoryDto> Inventories { get; } = new List<InventoryDto>();
    public UOMCategoryDto UOMCategory { get; set; } = null!;
}
public partial class UOMCategoryDto : BaseDtoReferenceType<UOMCategoryDto, Entities.UOMCategory>
{
    public IList<UOMDto> UOMs { get; } = new List<UOMDto>();
}
public class UserDto : BaseDtoType<UserDto, Entities.User>
{
    public Guid PersonId { get; set; }
    public int UserTypeId { get; set; }
    public double ApprovalWeight { get; set; }
    public string CellNo { get; set; } = null!;
    public string EMail { get; set; } = null!;

    public PersonDto Person { get; set; } = null!;
    public UserTypeDto UserType { get; set; } = null!;
}
public class UserTypeDto : BaseDtoReferenceType<UserTypeDto, Entities.UserType>
{
    public List<UserDto> Users { get; } = new List<UserDto>();
}
public partial class VehicleTypeDto : BaseDtoReferenceType<VehicleTypeDto, Entities.VehicleType>
{
    public IList<MobileWarehouseDto> MobileWarehouses { get; } = new List<MobileWarehouseDto>();
}
public class WarehouseDto : BaseDtoType<WarehouseDto, Entities.Warehouse>
{
    public Guid CompanyId { get; set; }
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

    public IList<ApprovalHeaderDto> ApprovalHeaders { get; } = new List<ApprovalHeaderDto>();
    public CompanyDto Company { get; set; } = null!;
    public IList<InventoryDto> Inventories { get; } = new List<InventoryDto>();
    public IList<WarehouseDto> InverseParentWarehouse { get; } = new List<WarehouseDto>();
    public IList<MobileWarehouseDto> MobileWarehouses { get; } = new List<MobileWarehouseDto>();
    public WarehouseDto? ParentWarehouse { get; set; }
    public RegionDto Region { get; set; } = null!;
    public IList<StockTakeDto> StockTakes { get; } = new List<StockTakeDto>();
    public IList<StockTicketDto> StockTicketFromWarehouses { get; } = new List<StockTicketDto>();
    public IList<StockTicketDto> StockTicketToWarehouses { get; } = new List<StockTicketDto>();
    public IList<StockTicketWorkflowDto> StockTicketWorkflows { get; } = new List<StockTicketWorkflowDto>();
    public IList<StockTransactionDto> StockTransactions { get; } = new List<StockTransactionDto>();
    public IList<WarehouseBarcodeDto> WarehouseBarcodes { get; } = new List<WarehouseBarcodeDto>();
    public IList<WarehouseCertificateDto> WarehouseCertificates { get; } = new List<WarehouseCertificateDto>();
    public IList<WarehouseLocationDto> WarehouseLocations { get; } = new List<WarehouseLocationDto>();
    public WarehouseType WarehouseType { get; set; } = null!;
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

    public List<InventoryDto> Inventories { get; } = new List<InventoryDto>();
    public IList<InventoryWarehouseLocationDto> InventoryWarehouseLocations { get; } = new List<InventoryWarehouseLocationDto>();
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

    public List<WarehouseDto> Warehouses { get; } = new List<WarehouseDto>();
}
public class WorkflowDto : BaseDtoType<WorkflowDto, Entities.Workflow>
{
    public int WorkflowTypeId { get; set; }
    public int WorkflowStatusId { get; set; }

    public StockTicketWorkflowDto? StockTicketWorkflow { get; set; }
    public WorkflowStatusDto WorkflowStatus { get; set; } = null!;
    public WorkflowTypeDto WorkflowType { get; set; } = null!;
}
public class WorkflowStatusDto : BaseDtoReferenceType<WorkflowStatusDto, Entities.WorkflowStatus>
{
    public int WorkflowTypeId { get; set; }

    public WorkflowTypeDto WorkflowType { get; set; } = null!;
    public List<WorkflowDto> Workflows { get; } = new List<WorkflowDto>();
}
public class WorkflowTypeDto : BaseDtoReferenceType<WorkflowTypeDto, Entities.WorkflowType>
{
    public List<WorkflowStatusDto> WorkflowStatuses { get; } = new List<WorkflowStatusDto>();
    public List<WorkflowDto> Workflows { get; } = new List<WorkflowDto>();
}
