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
    public string GPSCoOrdinates { get; set; } = null!;

    public AddressTypeDto AddressType { get; set; } = null!;
    public RegionDto Region { get; set; } = null!;
    public List<CourierDto> Couriers { get; } = new List<CourierDto>();
    public List<RetailerDto> Retailers { get; } = new List<RetailerDto>();
    public List<SupplierDto> Suppliers { get; } = new List<SupplierDto>();
    public List<WarehouseDto> Warehouses { get; } = new List<WarehouseDto>();
}
public class AddressTypeDto : BaseDtoReferenceType<AddressTypeDto, Entities.AddressType>
{
    public List<AddressDto> Addresses { get; } = new List<AddressDto>();
}
public class ApprovalEvidenceDto : BaseDtoType<ApprovalEvidenceDto, Entities.ApprovalEvidence>
{
    public Guid ApprovalHeaderId { get; set; }
    public Guid ApprovalRequiredAuthId { get; set; }
    public int ApprovalEvidenceStatusId { get; set; }
    public string ActionRequestUrl { get; set; } = null!;
    public string DigitalSignature { get; set; } = null!;
    public string? Note { get; set; }


    public ApprovalEvidenceStatusDto ApprovalEvidenceStatus { get; set; } = null!;
    public List<ApprovalEvidenceStatusChangeDto> ApprovalEvidenceStatusChanges { get; } = new List<ApprovalEvidenceStatusChangeDto>();
    public ApprovalHeaderDto ApprovalHeader { get; set; } = null!;
    public ApprovalRequiredAuthDto ApprovalRequiredAuth { get; set; } = null!;
    public List<JobCardApprovalDto> JobCardApprovals { get; } = new List<JobCardApprovalDto>();
    public List<PurchaseRequisitionApprovalDto> PurchaseRequisitionApprovals { get; } = new List<PurchaseRequisitionApprovalDto>();
    public List<StockTakeApprovalDto> StockTakeApprovals { get; } = new List<StockTakeApprovalDto>();
    public List<StockTicketApprovalDto> StockTicketApprovals { get; } = new List<StockTicketApprovalDto>();
}
public class ApprovalEvidenceStatusDto : BaseDtoReferenceType<ApprovalEvidenceStatusDto, Entities.ApprovalEvidenceStatus>
{
    public List<ApprovalEvidenceStatusChangeDto> ApprovalEvidenceStatusChanges { get; } = new List<ApprovalEvidenceStatusChangeDto>();
    public List<ApprovalEvidenceDto> ApprovalEvidences { get; } = new List<ApprovalEvidenceDto>();
}
public class ApprovalEvidenceStatusChangeDto : BaseDtoType<ApprovalEvidenceStatusChangeDto, Entities.ApprovalEvidenceStatusChange>
{
    public Guid ApprovalHeaderId { get; set; }
    public Guid ApprovalEvidenceId { get; set; }
    public int ApprovalEvidenceStatusId { get; set; }
    public string Note { get; set; } = null!;

    public ApprovalEvidenceDto ApprovalEvidence { get; set; } = null!;
    public ApprovalEvidenceStatusDto ApprovalEvidenceStatus { get; set; } = null!;
    public ApprovalHeaderDto ApprovalHeader { get; set; } = null!;
}
public class ApprovalHeaderDto : BaseDtoType<ApprovalHeaderDto, Entities.ApprovalHeader>
{
    public Guid? WarehouseId { get; set; }
    public int ApprovalTypeId { get; set; }
    public string? Description { get; set; }

    public List<ApprovalEvidenceStatusChangeDto> ApprovalEvidenceStatusChanges { get; } = new List<ApprovalEvidenceStatusChangeDto>();
    public List<ApprovalEvidenceDto> ApprovalEvidences { get; } = new List<ApprovalEvidenceDto>();
    public List<ApprovalRequiredAuthDto> ApprovalRequiredAuths { get; } = new List<ApprovalRequiredAuthDto>();
    public ApprovalTypeDto ApprovalType { get; set; } = null!;
    public JobCardApprovalHeaderDto? JobCardApprovalHeader { get; set; }
    public List<PurchaseRequisitionApprovalDto> PurchaseRequisitionApprovals { get; } = new List<PurchaseRequisitionApprovalDto>();
    public List<StockTakeApprovalDto> StockTakeApprovals { get; } = new List<StockTakeApprovalDto>();
    public StockTicketApprovalHeaderDto? StockTicketApprovalHeader { get; set; }
    public WarehouseDto? Warehouse { get; set; }
}
public class ApprovalRequiredAuthDto : BaseDtoType<ApprovalRequiredAuthDto, Entities.ApprovalRequiredAuth>
{
    public Guid ApprovalHeaderId { get; set; }
    public Guid UserId { get; set; }
    public int Weight { get; set; }

    public List<ApprovalEvidenceDto> ApprovalEvidences { get; } = new List<ApprovalEvidenceDto>();
    public ApprovalHeaderDto ApprovalHeader { get; set; } = null!;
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
public class CacheKeyDto : BaseDtoType<CacheKeyDto, Entities.CacheKey>
{
    public string KeyName { get; set; } = null!;
    public string KeyValue { get; set; } = null!;
}
public class ContactDetailDto : BaseDtoType<ContactDetailDto, Entities.ContactDetail>
{
    public Guid ContactPersonId { get; set; }
    public int ContactDetailTypeId { get; set; }
    public string ContactValue { get; set; } = null!;
    public bool IsPrimary { get; set; }

    public ContactDetailTypeDto ContactDetailType { get; set; } = null!;
    public ContactPersonDto ContactPerson { get; set; } = null!;
}
public class ContactDetailTypeDto : BaseDtoReferenceType<ContactDetailTypeDto, Entities.ContactDetailType> {
    public List<ContactDetailDto> ContactDetails { get; } = new List<ContactDetailDto>();
}
public class ContactPersonDto : BaseDtoType<ContactPersonDto, Entities.ContactPerson>
{
    public int ContactTypeId { get; set; }
    public int TitleId { get; set; }
    public int GenderId { get; set; }
    public string FirstName { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public string Designation { get; set; } = null!;
    public string Salutation { get; set; } = null!;
    public string Discriminator { get; set; } = null!;
    public Guid DiscriminatorId { get; set; }

    public List<ContactDetailDto> ContactDetails { get; } = new List<ContactDetailDto>();
    public ContactTypeDto ContactType { get; set; } = null!;
    public GenderDto? Gender { get; set; }
    public List<CourierDto> Couriers { get; } = new List<CourierDto>();
    public List<RetailerDto> Retailers { get; } = new List<RetailerDto>();
    public List<SupplierDto> Suppliers { get; } = new List<SupplierDto>();
    public List<WarehouseDto> Warehouses { get; } = new List<WarehouseDto>();
}
public class ContactTypeDto : BaseDtoReferenceType<ContactTypeDto, Entities.ContactType>
{
    public List<ContactPersonDto> ContactPeople { get; } = new List<ContactPersonDto>();
}
public class CountryDto : BaseDtoReferenceType<CountryDto, Entities.Country>
{
    public string CultureInfo { get; set; } = null!;
    
    public List<ProvinceDto> Provinces { get; } = new List<ProvinceDto>();
    public List<RegionDto> Regions { get; } = new List<RegionDto>();
}
public class CourierDto : BaseDtoType<CourierDto, Entities.Courier>
{
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public bool HasSLA { get; set; }

    public List<CourierDriverDto> CourierDrivers { get; } = new List<CourierDriverDto>();
    public List<CourierWarehouseDto> CourierWarehouses { get; } = new List<CourierWarehouseDto>();
    public List<AddressDto> Addresses { get; } = new List<AddressDto>();
    public List<ContactPersonDto> ContactPeople { get; } = new List<ContactPersonDto>();
}
public class CourierDriverDto : BaseDtoType<CourierDriverDto, Entities.CourierDriver>
{
    public Guid CourierId { get; set; }
    public string IdCardScan { get; set; } = null!;
    public string VehicleLicenseScan { get; set; } = null!;
    public string CellNumber { get; set; } = null!;
    public bool HasFlags { get; set; }

    public CourierDto Courier { get; set; } = null!;
    public List<CourierWarehouseDto> CourierWarehouses { get; } = new List<CourierWarehouseDto>();
}
public class CourierWarehouseDto : BaseDtoType<CourierWarehouseDto, Entities.CourierWarehouse>
{
    public Guid WarehouseId { get; set; }
    public Guid CourierId { get; set; }
    public Guid CourierDriverId { get; set; }

    public CourierDto Courier { get; set; } = null!;
    public CourierDriverDto CourierDriver { get; set; } = null!;
    public WarehouseDto Warehouse { get; set; } = null!;
}
public class CRMCaseDto : BaseDtoType<CRMCaseDto, Entities.CRMCase>
{
    public int CRMCaseTypeId { get; set; }
    public int CRMCasePriorityId { get; set; }
    public int CRMCaseSourceId { get; set; }
    public int CRMCaseProblemTypeId { get; set; }
    public int CRMCaseStatusId { get; set; }
    public Guid RetailerId { get; set; }
    public string ReferenceNo { get; set; } = null!;
    public string Description { get; set; } = null!;
    public Guid ReferenceCRMCaseId { get; set; }
    public int CurrentStatusId { get; set; }

    public CRMCaseAssignedToTeamDto? CRMCaseAssignedToTeam { get; set; }
    public CRMCaseAssignedToUserDto? CRMCaseAssignedToUser { get; set; }
    public List<CRMCaseDocumentDto> CRMCaseDocuments { get; } = new List<CRMCaseDocumentDto>();
    public List<CRMCaseNoteDto> CRMCaseNotes { get; } = new List<CRMCaseNoteDto>();
    public CRMCasePriorityDto CRMCasePriority { get; set; } = null!;
    public CRMCaseProblemTypeDto CRMCaseProblemType { get; set; } = null!;
    public CRMCaseSourceDto CRMCaseSource { get; set; } = null!;
    public CRMCaseStatusDto CRMCaseStatus { get; set; } = null!;
    public List<CRMCaseStatusChangeDto> CRMCaseStatusChanges { get; } = new List<CRMCaseStatusChangeDto>();
    public CRMCaseTypeDto CRMCaseType { get; set; } = null!;
    public List<JobCardDto> JobCards { get; } = new List<JobCardDto>();
    public RetailerDto? Retailer { get; set; }
}
public class CRMCaseProblemTypeDto : BaseDtoReferenceType<CRMCaseProblemTypeDto, Entities.CRMCaseProblemType>
{
    public List<CRMCaseDto> CRMCases { get; } = new List<CRMCaseDto>();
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
    public Guid UserId { get; set; }

    public CRMCaseDto CRMCase { get; set; } = null!;
    public UserDto User { get; set; } = null!;
}
public class CRMTeamDto : BaseDtoType<CRMTeamDto, Entities.CRMTeam>
{

    public string? Description { get; set; }

    public List<CRMCaseDto> AssignedCases { get; } = new List<CRMCaseDto>();
    public List<UserDto> TeamMembers { get; } = new List<UserDto>();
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
public class CRMCasePriorityDto : BaseDtoReferenceType<CRMCasePriorityDto, Entities.CRMCasePriority>
{
    public List<CRMCaseDto> CRMCases { get; } = new List<CRMCaseDto>();
}
public class CRMCaseSourceDto : BaseDtoReferenceType<CRMCaseSourceDto, Entities.CRMCaseSource>
{
    public List<CRMCaseDto> CRMCases { get; } = new List<CRMCaseDto>();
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

    public CRMCaseDto CRMCase { get; set; } = null!;
    public CRMCaseStatusDto? CRMCaseStatus { get; set; }
}
public class CRMCaseTypeDto : BaseDtoReferenceType<CRMCaseTypeDto, Entities.CRMCaseType>
{
    public List<CRMCaseDto> CRMCases { get; } = new List<CRMCaseDto>();
}
public class DeviceDto : BaseDtoType<DeviceDto, Entities.Device>
{
    public int DeviceStatusId { get; set; }
    public string MakeModel { get; set; } = null!;
    public string SerialNo { get; set; } = null!;
    public string PlatformVersion { get; set; } = null!;

    public DeviceStatusDto DeviceStatus { get; set; } = null!;
    public List<MobileWarehouseDto> MobileWarehouses { get; } = new List<MobileWarehouseDto>();
    public List<UserDto> Users { get; } = new List<UserDto>();
}
public class DeviceStatusDto : BaseDtoReferenceType<DeviceStatusDto, Entities.DeviceStatus>
{
    public List<DeviceDto> Devices { get; } = new List<DeviceDto>();
}
public class DocumentDto : BaseDtoType<DocumentDto, Entities.Document>
{
    public int DocumentCategoryId { get; set; }
    public int DocumentTypeId { get; set; }
    public string FileName { get; set; } = null!;
    public string MimeType { get; set; } = null!;
    public string HashSignature { get; set; } = null!;
    public Guid ReferenceNo { get; set; }
    public Guid EncryptionSalt { get; set; }
    public DateTimeOffset StorageDate { get; set; }
    public string StorageDirectory { get; set; } = null!;
    public string SourcedFrom { get; set; } = null!;
    public Guid UploadedBy { get; set; }

    public List<CRMCaseDocumentDto> CRMCaseDocuments { get; } = new List<CRMCaseDocumentDto>();
    public DocumentBarcodeDto? DocumentBarcode { get; set; }
    public DocumentCategoryDto DocumentCategory { get; set; } = null!;
    public DocumentTypeDto DocumentType { get; set; } = null!;
    public List<RetailerDocumentDto> RetailerDocuments { get; } = new List<RetailerDocumentDto>();
    public List<SupplierDocumentDto> SupplierDocuments { get; } = new List<SupplierDocumentDto>();
    public UserDto UploadedByUser { get; set; } = null!;
    public List<WarehouseDocumentDto> WarehouseDocuments { get; } = new List<WarehouseDocumentDto>();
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
public class GenderDto : BaseDtoReferenceType<GenderDto, Entities.Gender> {
    public List<ContactPersonDto> ContactPeople { get; } = new List<ContactPersonDto>();
}
public class InventoryDto : BaseDtoType<InventoryDto, Entities.Inventory>
{
    public Guid WarehouseId { get; set; }
    public Guid WarehouseLocationId { get; set; }
    public Guid ProductId { get; set; }
    public int UOMId { get; set; }
    public int InventoryStatusId { get; set; }
    public string SerialNumber { get; set; } = null!;
    public int QtyOnHand { get; set; }
    public int MinStockLevel { get; set; }
    public int MaxStockLevel { get; set; }
    public int ReOrderLevel { get; set; }
    public DateTimeOffset DateReceived { get; set; }
    public DateTimeOffset DateIssued { get; set; }
    public string Notes { get; set; } = null!;
    public bool IsDiscontinued { get; set; }

    public InventoryBarcodeDto? InventoryBarcode { get; set; }
    public InventoryStatusDto InventoryStatus { get; set; } = null!;
    public ProductDto Product { get; set; } = null!;
    public List<StockAdjustmentItemDto> StockAdjustmentItems { get; } = new List<StockAdjustmentItemDto>();
    public List<StockTakeItemDto> StockTakeItems { get; } = new List<StockTakeItemDto>();
    public List<StockTicketItemDto> StockTicketItems { get; } = new List<StockTicketItemDto>();
    public UOMDto UOM { get; set; } = null!;
    public WarehouseDto Warehouse { get; set; } = null!;
    public WarehouseLocationDto WarehouseLocation { get; set; } = null!;
    public List<PhotoDto> Photos { get; } = new List<PhotoDto>();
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
public class JobCardDto : BaseDtoType<JobCardDto, Entities.JobCard>
{
    public Guid CRMCaseId { get; set; }
    public int JobCardTypeId { get; set; }
    public int CurrentStatusId { get; set; }
    public Guid AssignedToId { get; set; }

    public UserDto? AssignedTo { get; set; }
    public CRMCaseDto CRMCase { get; set; } = null!;
    public JobCardStatusDto CurrentStatus { get; set; } = null!;
    public List<JobCardApprovalDto> JobCardApprovals { get; } = new List<JobCardApprovalDto>();
    public JobCardCaseDetailDto? JobCardCaseDetail { get; set; }
    public List<JobCardOperatingTimeDto> JobCardOperatingTimes { get; } = new List<JobCardOperatingTimeDto>();
    public List<JobCardStatusChangeDto> JobCardStatusChanges { get; } = new List<JobCardStatusChangeDto>();
    public JobCardTypeDto JobCardType { get; set; } = null!;
    public List<PhotoDto> Photos { get; } = new List<PhotoDto>();
    public List<StockTicketDto> StockTickets { get; } = new List<StockTicketDto>();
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
public class JobCardStatusChangeDto : BaseDtoType<JobCardStatusChangeDto, Entities.JobCardStatusChange>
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
public class ManufacturerDto : BaseDtoType<ManufacturerDto, Entities.Manufacturer>
{
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;

    public List<ProductDto> Products { get; } = new List<ProductDto>();
}
public class MobileWarehouseDto : BaseDtoType<MobileWarehouseDto, Entities.MobileWarehouse>
{
    public Guid WarehouseId { get; set; }
    public Guid DeviceId { get; set; }
    public Guid UserId { get; set; }
    public string VehicleRegistration { get; set; } = null!;

    public DeviceDto Device { get; set; } = null!;
    public UserDto User { get; set; } = null!;
    public WarehouseDto Warehouse { get; set; } = null!;
}
public class ProductDto : BaseDtoType<ProductDto, Entities.Product>
{
    public Guid ManufacturerId { get; set; }
    public Guid SupplierId { get; set; }
    public int ProductClassId { get; set; }
    public int ProductStatusId { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public float UnitPrice { get; set; }
    public string CurrencyCode { get; set; } = null!;
    public bool EnforceUniqueness { get; set; }
    public bool IsDiscontinued { get; set; }

    public List<InventoryDto> Inventories { get; } = new List<InventoryDto>();
    public ManufacturerDto Manufacturer { get; set; } = null!;
    public ProductCategoryDto ProductCategory { get; set; } = null!;
    public ProductClassDto ProductClass { get; set; } = null!;
    public ProductStatusDto ProductStatus { get; set; } = null!;
    public List<PurchaseRequisitionItemDto> PurchaseRequisitionItems { get; } = new List<PurchaseRequisitionItemDto>();
    public List<StockRequestItemDto> StockRequestItems { get; } = new List<StockRequestItemDto>();
    public SupplierDto Supplier { get; set; } = null!;
    public List<BarcodeDto> Barcodes { get; } = new List<BarcodeDto>();
    public List<PhotoDto> Photos { get; } = new List<PhotoDto>();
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
public partial class PhotoTagDto : BaseDtoType<PhotoTagDto, Entities.PhotoTag>
{
    public Guid PhotoId { get; set; }
    public string Tag { get; set; } = null!;

    public virtual PhotoDto Photo { get; set; } = null!;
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
public class ProvinceDto : BaseDtoReferenceType<ProvinceDto, Entities.Province>
{
    public int CountryId { get; set; }

    public CountryDto Country { get; set; } = null!;
    public List<RegionDto> Regions { get; } = new List<RegionDto>();
}
public class PurchaseRequisitionDto : BaseDtoType<PurchaseRequisitionDto, Entities.PurchaseRequisition>
{
    public Guid SupplierId { get; set; }
    public int PurchaseRequisitionStatusId { get; set; }
    public DateTimeOffset RequestDate { get; set; }
    public Guid RequestorId { get; set; }
    public string Notes { get; set; } = null!;
    public int RequestStatusId { get; set; }
    public int RequestReasonId { get; set; }
    public int RequestReasonOther { get; set; }

    public List<PurchaseRequisitionApprovalDto> PurchaseRequisitionApprovals { get; } = new List<PurchaseRequisitionApprovalDto>();
    public List<PurchaseRequisitionItemDto> PurchaseRequisitionItems { get; } = new List<PurchaseRequisitionItemDto>();
    public PurchaseRequisitionStatusDto PurchaseRequisitionStatus { get; set; } = null!;
    public SupplierDto Supplier { get; set; } = null!;
}
public class PurchaseRequisitionApprovalDto : BaseDtoType<PurchaseRequisitionApprovalDto, Entities.PurchaseRequisitionApproval>
{
    public Guid ApprovalHeaderId { get; set; }
    public Guid ApprovalEvidenceId { get; set; }
    public Guid PurchaseRequisitionId { get; set; }
    public ApprovalEvidenceDto ApprovalEvidence { get; set; } = null!;
    public ApprovalHeaderDto ApprovalHeader { get; set; } = null!;
    public PurchaseRequisitionDto PurchaseRequisition { get; set; } = null!;
}
public class PurchaseRequisitionItemDto : BaseDtoType<PurchaseRequisitionItemDto, Entities.PurchaseRequisitionItem>
{
    public Guid PurchaseRequisitionId { get; set; }
    public Guid ProductId { get; set; }
    public int PurchaseRequisitionStatusId { get; set; }
    public string SKU { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public float UnitPrice { get; set; }
    public string CurrencyCode { get; set; } = null!;
    public int UOMId { get; set; }

    public ProductDto Product { get; set; } = null!;
    public PurchaseRequisitionDto PurchaseRequisition { get; set; } = null!;
    public PurchaseRequisitionStatusDto PurchaseRequisitionStatus { get; set; } = null!;
    public UOMDto UOM { get; set; } = null!;
}
public class PurchaseRequisitionStatusDto : BaseDtoReferenceType<PurchaseRequisitionStatusDto, Entities.PurchaseRequisitionStatus>
{
    public List<PurchaseRequisitionItemDto> PurchaseRequisitionItems { get; } = new List<PurchaseRequisitionItemDto>();
    public List<PurchaseRequisitionDto> PurchaseRequisitions { get; } = new List<PurchaseRequisitionDto>();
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
public class QuestionnaireTypeDto : BaseDtoReferenceType<QuestionnaireTypeDto, Entities.QuestionnaireType>
{
    public List<QuestionnaireDto> Questionnaires { get; } = new List<QuestionnaireDto>();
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
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int SortId { get; set; }

    public int CountryId { get; set; }
    public int ProvinceId { get; set; }

    public List<AddressDto> Addresses { get; } = new List<AddressDto>();
    public CountryDto Country { get; set; } = null!;
    public ProvinceDto Province { get; set; } = null!;
    public List<RetailerDto> Retailers { get; } = new List<RetailerDto>();
    public List<WarehouseDto> Warehouses { get; } = new List<WarehouseDto>();
}
public class RetailerDto : BaseDtoType<RetailerDto, Entities.Retailer>
{
    public Guid RegionId { get; set; }
    public int RetailerStatusId { get; set; }
    public Guid ReportToRetailerId { get; set; }
    public Guid BillToRetailerId { get; set; }
    public string RetailerId { get; set; } = null!;
    public string Type { get; set; } = null!;
    public string RetailerName { get; set; } = null!;
    public string TradingAs { get; set; } = null!;

    public List<CRMCaseDto> CRMCases { get; } = new List<CRMCaseDto>();
    public List<RetailerDto> InverseReportToRetailer { get; } = new List<RetailerDto>();
    public RegionDto Region { get; set; } = null!;
    public RetailerDto? ReportToRetailer { get; set; }
    public List<RetailerDocumentDto> RetailerDocuments { get; } = new List<RetailerDocumentDto>();
    public RetailerInfoDto? RetailerInfo { get; set; }
    public List<RetailerNoteDto> RetailerNotes { get; } = new List<RetailerNoteDto>();
    public RetailerStatusDto RetailerStatus { get; set; } = null!;
    public List<RetailerTellerDto> RetailerTellers { get; } = new List<RetailerTellerDto>();
    public List<RetailerTerminalDto> RetailerTerminals { get; } = new List<RetailerTerminalDto>();
    public List<RetailerWarehouseDto> RetailerWarehouses { get; } = new List<RetailerWarehouseDto>();
    public List<AddressDto> Addresses { get; } = new List<AddressDto>();
    public List<ContactPersonDto> ContactPeople { get; } = new List<ContactPersonDto>();
}
public class RetailerDocumentDto : BaseDtoType<RetailerDocumentDto, Entities.RetailerDocument>
{
    public Guid RetailerId { get; set; }
    public Guid DocumentId { get; set; }
    public Guid ReferenceNo { get; set; }

    public DocumentDto Document { get; set; } = null!;
    public RetailerDto Retailer { get; set; } = null!;
}
public class RetailerInfoDto
{
    public Guid RetailerId { get; set; }
    public string CashingType { get; set; } = null!;
    public string CommissionClass { get; set; } = null!;
    public string FinancialClass { get; set; } = null!;
    public string B2BChannelId { get; set; } = null!;
    public string BusinessType { get; set; } = null!;
    public DateTimeOffset ContractExpiryDate { get; set; }
    public string ChainStoreNumber { get; set; } = null!;
    public bool IsAutoCash { get; set; }
    public bool IsVatRegistered { get; set; }
    public string VatRegNumber { get; set; } = null!;
    public string TaxName { get; set; } = null!;

    public RetailerDto Retailer { get; set; } = null!;
}
public class RetailerNoteDto : BaseDtoType<RetailerNoteDto, Entities.RetailerNote>
{
    public Guid RetailerId { get; set; }
    public string Description { get; set; } = null!;

    public RetailerDto Retailer { get; set; } = null!;
}
public class RetailerStatusDto : BaseDtoReferenceType<RetailerStatusDto, Entities.RetailerStatus>
{
    public List<RetailerDto> Retailers { get; } = new List<RetailerDto>();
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

    public RetailerDto Retailer { get; set; } = null!;
}
public class RetailerTerminalDto : BaseDtoType<RetailerTerminalDto, Entities.RetailerTerminal>
{
    public Guid RetailerId { get; set; }
    public Guid RetailerTellerId { get; set; }
    public string TerminalNumber { get; set; } = null!;
    public string DeviceType { get; set; } = null!;
    public string TemplateName { get; set; } = null!;
    public int DeviceStatusId { get; set; }
    public string FinancialClass { get; set; } = null!;
    public string CommisionClass { get; set; } = null!;
    public DateTimeOffset ActivationDate { get; set; }

    public RetailerDto Retailer { get; set; } = null!;
}
public class RetailerWarehouseDto
{
    public Guid WarehouseId { get; set; }
    public Guid RetailerId { get; set; }
    public bool IsActive { get; set; }

    public RetailerDto Retailer { get; set; } = null!;
    public WarehouseDto Warehouse { get; set; } = null!;
}
public class StockRequestDto : BaseDtoType<StockRequestDto, Entities.StockRequest>
{
    public Guid WarehouseId { get; set; }
    public Guid RequestedBy { get; set; }
    public DateTimeOffset RequestDate { get; set; }
    public int StockRequestStatusId { get; set; }
    public int StockRequestReasonId { get; set; }
    public string StockRequestReasonOther { get; set; } = null!;

    public List<StockRequestItemDto> StockRequestItems { get; } = new List<StockRequestItemDto>();
    public StockRequestReasonDto StockRequestReason { get; set; } = null!;
    public StockRequestStatusDto StockRequestStatus { get; set; } = null!;
}
public class StockRequestItemDto : BaseDtoType<StockRequestItemDto, Entities.StockRequestItem>
{
    public Guid StockRequestId { get; set; }
    public Guid ProductId { get; set; }
    public int StockRequestStatusId { get; set; }
    public int StockRequestReasonId { get; set; }
    public string StockRequestReasonOther { get; set; } = null!;

    public ProductDto Product { get; set; } = null!;
    public StockRequestDto StockRequest { get; set; } = null!;
    public StockRequestReasonDto StockRequestReason { get; set; } = null!;
    public StockRequestStatusDto StockRequestStatus { get; set; } = null!;
}
public class StockRequestReasonDto : BaseDtoReferenceType<StockRequestReasonDto, Entities.StockRequestReason>
{
    public List<StockRequestItemDto> StockRequestItems { get; } = new List<StockRequestItemDto>();
    public List<StockRequestDto> StockRequests { get; } = new List<StockRequestDto>();
}
public class StockRequestStatusDto : BaseDtoReferenceType<StockRequestStatusDto, Entities.StockRequestStatus>
{
    public List<StockRequestItemDto> StockRequestItems { get; } = new List<StockRequestItemDto>();
    public List<StockRequestDto> StockRequests { get; } = new List<StockRequestDto>();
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
public class StockTicketStatusChangeDto : BaseDtoType<StockTicketStatusChangeDto, Entities.StockTicketStatusChange>
{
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
public class SupplierDto : BaseDtoType<SupplierDto, Entities.Supplier>
{
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;

    public List<ProductDto> Products { get; } = new List<ProductDto>();
    public List<PurchaseRequisitionDto> PurchaseRequisitions { get; } = new List<PurchaseRequisitionDto>();
    public List<SupplierDocumentDto> SupplierDocuments { get; } = new List<SupplierDocumentDto>();
    public List<AddressDto> Addresses { get; } = new List<AddressDto>();
    public List<ContactPersonDto> ContactPeople { get; } = new List<ContactPersonDto>();
}
public class SupplierDocumentDto : BaseDtoType<SupplierDocumentDto, Entities.SupplierDocument>
{
    public Guid SupplierId { get; set; }
    public Guid DocumentId { get; set; }
    public Guid ReferenceNo { get; set; }

    public DocumentDto Document { get; set; } = null!;
    public SupplierDto Supplier { get; set; } = null!;
}
public class UOMDto : BaseDtoReferenceType<UOMDto, Entities.UOM>
{
    public List<InventoryDto> Inventories { get; } = new List<InventoryDto>();
    public List<PurchaseRequisitionItemDto> PurchaseRequisitionItems { get; } = new List<PurchaseRequisitionItemDto>();
}
public class UserDto : BaseDtoType<UserDto, Entities.User>
{
    public int UserTypeId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string HashedIDNumber { get; set; } = null!;
    public string Department { get; set; } = null!;
    public double ApprovalWeight { get; set; }
    public string CellNo { get; set; } = null!;
    public string EMail { get; set; } = null!;

    public List<CRMCaseAssignedToUserDto> CRMCaseAssignedToUsers { get; } = new List<CRMCaseAssignedToUserDto>();
    public List<DocumentDto> Documents { get; } = new List<DocumentDto>();
    public List<JobCardDto> JobCards { get; } = new List<JobCardDto>();
    public List<MobileWarehouseDto> MobileWarehouses { get; } = new List<MobileWarehouseDto>();
    public UserTypeDto UserType { get; set; } = null!;
    public List<CRMTeamDto> CRMTeams { get; } = new List<CRMTeamDto>();
    public List<DeviceDto> Devices { get; } = new List<DeviceDto>();
    public List<WarehouseDto> Warehouses { get; } = new List<WarehouseDto>();
}
public class UserTypeDto : BaseDtoReferenceType<UserTypeDto, Entities.UserType>
{
    public List<UserDto> Users { get; } = new List<UserDto>();
}
public class WarehouseDto : BaseDtoType<WarehouseDto, Entities.Warehouse>
{
    public Guid RegionId { get; set; }
    public int WarehouseTypeId { get; set; }
    public Guid? ParentWarehouseId { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string GPSLocation { get; set; } = null!;
    public string Notes { get; set; } = null!;

    public List<ApprovalHeaderDto> ApprovalHeaders { get; } = new List<ApprovalHeaderDto>();
    public List<CourierWarehouseDto> CourierWarehouses { get; } = new List<CourierWarehouseDto>();
    public List<InventoryDto> Inventory { get; } = new List<InventoryDto>();
    //public List<WarehouseDto> InverseParentWarehouse { get; } = new List<WarehouseDto>();
    public List<MobileWarehouseDto> MobileWarehouses { get; } = new List<MobileWarehouseDto>();
    public WarehouseDto? ParentWarehouse { get; set; }
    public RegionDto Region { get; set; } = null!;
    public List<RetailerWarehouseDto> RetailerWarehouses { get; } = new List<RetailerWarehouseDto>();
    public List<StockTakeDto> StockTakes { get; } = new List<StockTakeDto>();
    public List<StockTicketDto> FromWarehouseStockTickets { get; } = new List<StockTicketDto>();
    public List<StockTicketDto> ToWarehouseStockTickets { get; } = new List<StockTicketDto>();
    public List<StockTicketWorkflowDto> StockTicketWorkflows { get; } = new List<StockTicketWorkflowDto>();
    public List<StockTransactionDto> StockTransactions { get; } = new List<StockTransactionDto>();
    public List<WarehouseBarcodeDto> WarehouseBarcodes { get; } = new List<WarehouseBarcodeDto>();
    public List<WarehouseCertificateDto> WarehouseCertificates { get; } = new List<WarehouseCertificateDto>();
    public List<WarehouseDocumentDto> WarehouseDocuments { get; } = new List<WarehouseDocumentDto>();
    public List<WarehouseLocationDto> WarehouseLocations { get; } = new List<WarehouseLocationDto>();
    public WarehouseTypeDto WarehouseType { get; set; } = null!;
    public List<AddressDto> Addresses { get; } = new List<AddressDto>();
    public List<ContactPersonDto> ContactPeople { get; } = new List<ContactPersonDto>();
    public List<UserDto> Users { get; } = new List<UserDto>();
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
public class WarehouseDocumentDto : BaseDtoType<WarehouseDocumentDto, Entities.WarehouseDocument>
{
    public Guid WarehouseId { get; set; }
    public Guid DocumentId { get; set; }
    public Guid ReferenceNo { get; set; }

    public DocumentDto Document { get; set; } = null!;
    public WarehouseDto DocumentNavigation { get; set; } = null!;
}
public class WarehouseLocationDto : BaseDtoType<WarehouseLocationDto, Entities.WarehouseLocation>
{
    public Guid WarehouseId { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Store { get; set; } = null!;
    public string BinNumber { get; set; } = null!;

    public List<InventoryDto> Inventories { get; } = new List<InventoryDto>();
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
