using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Models.Entities;

namespace OMS.WMS.Data;

public partial class OMSWMSDbContext : DbContext
{
    public OMSWMSDbContext(DbContextOptions<OMSWMSDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AccountingPeriod> AccountingPeriods { get; set; }

    public virtual DbSet<Address> Addresses { get; set; }

    public virtual DbSet<AddressType> AddressTypes { get; set; }

    public virtual DbSet<ApprovalEvidence> ApprovalEvidences { get; set; }

    public virtual DbSet<ApprovalEvidenceStatus> ApprovalEvidenceStatuses { get; set; }

    public virtual DbSet<ApprovalEvidenceStatusChange> ApprovalEvidenceStatusChanges { get; set; }

    public virtual DbSet<ApprovalHeader> ApprovalHeaders { get; set; }

    public virtual DbSet<ApprovalRequiredAuth> ApprovalRequiredAuths { get; set; }

    public virtual DbSet<ApprovalType> ApprovalTypes { get; set; }

    public virtual DbSet<Barcode> Barcodes { get; set; }

    public virtual DbSet<BarcodeType> BarcodeTypes { get; set; }

    public virtual DbSet<CRMCase> CRMCases { get; set; }

    public virtual DbSet<CRMCaseAssignedToTeam> CRMCaseAssignedToTeams { get; set; }

    public virtual DbSet<CRMCaseAssignedToUser> CRMCaseAssignedToUsers { get; set; }

    public virtual DbSet<CRMCaseDocument> CRMCaseDocuments { get; set; }

    public virtual DbSet<CRMCaseDocumentStatus> CRMCaseDocumentStatuses { get; set; }

    public virtual DbSet<CRMCaseNote> CRMCaseNotes { get; set; }

    public virtual DbSet<CRMCasePriority> CRMCasePriorities { get; set; }

    public virtual DbSet<CRMCaseProblemType> CRMCaseProblemTypes { get; set; }

    public virtual DbSet<CRMCaseSource> CRMCaseSources { get; set; }

    public virtual DbSet<CRMCaseStatus> CRMCaseStatuses { get; set; }

    public virtual DbSet<CRMCaseStatusChange> CRMCaseStatusChanges { get; set; }

    public virtual DbSet<CRMCaseType> CRMCaseTypes { get; set; }

    public virtual DbSet<CRMTeam> CRMTeams { get; set; }

    public virtual DbSet<CacheKey> CacheKeys { get; set; }

    public virtual DbSet<ContactDetail> ContactDetails { get; set; }

    public virtual DbSet<ContactDetailType> ContactDetailTypes { get; set; }

    public virtual DbSet<ContactPerson> ContactPeople { get; set; }

    public virtual DbSet<ContactType> ContactTypes { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Courier> Couriers { get; set; }

    public virtual DbSet<CourierDriver> CourierDrivers { get; set; }

    public virtual DbSet<CourierWarehouse> CourierWarehouses { get; set; }

    public virtual DbSet<Device> Devices { get; set; }

    public virtual DbSet<DeviceStatus> DeviceStatuses { get; set; }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<DocumentBarcode> DocumentBarcodes { get; set; }

    public virtual DbSet<DocumentCategory> DocumentCategories { get; set; }

    public virtual DbSet<DocumentType> DocumentTypes { get; set; }

    public virtual DbSet<EventType> EventTypes { get; set; }

    public virtual DbSet<Gender> Genders { get; set; }

    public virtual DbSet<Inventory> Inventories { get; set; }

    public virtual DbSet<InventoryBarcode> InventoryBarcodes { get; set; }

    public virtual DbSet<InventoryStatus> InventoryStatuses { get; set; }

    public virtual DbSet<JobCard> JobCards { get; set; }

    public virtual DbSet<JobCardApproval> JobCardApprovals { get; set; }

    public virtual DbSet<JobCardApprovalHeader> JobCardApprovalHeaders { get; set; }

    public virtual DbSet<JobCardCaseDetail> JobCardCaseDetails { get; set; }

    public virtual DbSet<JobCardOperatingTime> JobCardOperatingTimes { get; set; }

    public virtual DbSet<JobCardStatus> JobCardStatuses { get; set; }

    public virtual DbSet<JobCardStatusChange> JobCardStatusChanges { get; set; }

    public virtual DbSet<JobCardType> JobCardTypes { get; set; }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<MobileWarehouse> MobileWarehouses { get; set; }

    public virtual DbSet<Person> People { get; set; }

    public virtual DbSet<Photo> Photos { get; set; }

    public virtual DbSet<PhotoTag> PhotoTags { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductCategory> ProductCategories { get; set; }

    public virtual DbSet<ProductClass> ProductClasses { get; set; }

    public virtual DbSet<ProductStatus> ProductStatuses { get; set; }

    public virtual DbSet<ProductType> ProductTypes { get; set; }

    public virtual DbSet<Province> Provinces { get; set; }

    public virtual DbSet<PurchaseRequisition> PurchaseRequisitions { get; set; }

    public virtual DbSet<PurchaseRequisitionApproval> PurchaseRequisitionApprovals { get; set; }

    public virtual DbSet<PurchaseRequisitionApprovalHeader> PurchaseRequisitionApprovalHeaders { get; set; }

    public virtual DbSet<PurchaseRequisitionItem> PurchaseRequisitionItems { get; set; }

    public virtual DbSet<PurchaseRequisitionStatus> PurchaseRequisitionStatuses { get; set; }

    public virtual DbSet<PushNotification> PushNotifications { get; set; }

    public virtual DbSet<PushNotificationType> PushNotificationTypes { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<QuestionResponse> QuestionResponses { get; set; }

    public virtual DbSet<QuestionSection> QuestionSections { get; set; }

    public virtual DbSet<Questionnaire> Questionnaires { get; set; }

    public virtual DbSet<QuestionnaireResponse> QuestionnaireResponses { get; set; }

    public virtual DbSet<QuestionnaireStatus> QuestionnaireStatuses { get; set; }

    public virtual DbSet<Region> Regions { get; set; }

    public virtual DbSet<Retailer> Retailers { get; set; }

    public virtual DbSet<RetailerDocument> RetailerDocuments { get; set; }

    public virtual DbSet<RetailerInfo> RetailerInfos { get; set; }

    public virtual DbSet<RetailerNote> RetailerNotes { get; set; }

    public virtual DbSet<RetailerStatus> RetailerStatuses { get; set; }

    public virtual DbSet<RetailerTeller> RetailerTellers { get; set; }

    public virtual DbSet<RetailerTerminal> RetailerTerminals { get; set; }

    public virtual DbSet<RetailerWarehouse> RetailerWarehouses { get; set; }

    public virtual DbSet<StockAdjustmentHeader> StockAdjustmentHeaders { get; set; }

    public virtual DbSet<StockAdjustmentItem> StockAdjustmentItems { get; set; }

    public virtual DbSet<StockAdjustmentReason> StockAdjustmentReasons { get; set; }

    public virtual DbSet<StockRequest> StockRequests { get; set; }

    public virtual DbSet<StockRequestItem> StockRequestItems { get; set; }

    public virtual DbSet<StockRequestReason> StockRequestReasons { get; set; }

    public virtual DbSet<StockRequestStatus> StockRequestStatuses { get; set; }

    public virtual DbSet<StockTake> StockTakes { get; set; }

    public virtual DbSet<StockTakeApproval> StockTakeApprovals { get; set; }

    public virtual DbSet<StockTakeApprovalHeader> StockTakeApprovalHeaders { get; set; }

    public virtual DbSet<StockTakeItem> StockTakeItems { get; set; }

    public virtual DbSet<StockTakeItemStatus> StockTakeItemStatuses { get; set; }

    public virtual DbSet<StockTakeStatus> StockTakeStatuses { get; set; }

    public virtual DbSet<StockTicket> StockTickets { get; set; }

    public virtual DbSet<StockTicketApproval> StockTicketApprovals { get; set; }

    public virtual DbSet<StockTicketApprovalHeader> StockTicketApprovalHeaders { get; set; }

    public virtual DbSet<StockTicketItem> StockTicketItems { get; set; }

    public virtual DbSet<StockTicketItemStatus> StockTicketItemStatuses { get; set; }

    public virtual DbSet<StockTicketStatus> StockTicketStatuses { get; set; }

    public virtual DbSet<StockTicketStatusChange> StockTicketStatusChanges { get; set; }

    public virtual DbSet<StockTicketType> StockTicketTypes { get; set; }

    public virtual DbSet<StockTicketWorkflow> StockTicketWorkflows { get; set; }

    public virtual DbSet<StockTransaction> StockTransactions { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<SupplierDocument> SupplierDocuments { get; set; }

    public virtual DbSet<UOM> UOMs { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserType> UserTypes { get; set; }

    public virtual DbSet<Warehouse> Warehouses { get; set; }

    public virtual DbSet<WarehouseBarcode> WarehouseBarcodes { get; set; }

    public virtual DbSet<WarehouseCertificate> WarehouseCertificates { get; set; }

    public virtual DbSet<WarehouseDocument> WarehouseDocuments { get; set; }

    public virtual DbSet<WarehouseLocation> WarehouseLocations { get; set; }

    public virtual DbSet<WarehouseLocationBarcode> WarehouseLocationBarcodes { get; set; }

    public virtual DbSet<WarehouseNotification> WarehouseNotifications { get; set; }

    public virtual DbSet<WarehouseType> WarehouseTypes { get; set; }

    public virtual DbSet<Workflow> Workflows { get; set; }

    public virtual DbSet<WorkflowStatus> WorkflowStatuses { get; set; }

    public virtual DbSet<WorkflowType> WorkflowTypes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccountingPeriod>(entity =>
        {
            entity.ToTable("AccountingPeriod", "wms");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.PeriodNo)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<Address>(entity =>
        {
            entity.ToTable("Address", "crm");

            entity.HasIndex(e => e.AddressTypeId, "IX_Address_AddressTypeId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.GPSCoOrdinates)
                .HasMaxLength(100)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.Line1).HasMaxLength(150);
            entity.Property(e => e.Line2).HasMaxLength(150);
            entity.Property(e => e.Line3).HasMaxLength(150);
            entity.Property(e => e.Line4)
                .HasMaxLength(150)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.PostalCode)
                .HasMaxLength(20)
                .HasDefaultValueSql("('')");

            entity.HasOne(d => d.AddressType).WithMany(p => p.Addresses)
                .HasForeignKey(d => d.AddressTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Address_AddressType");

            entity.HasOne(d => d.Region).WithMany(p => p.Addresses)
                .HasForeignKey(d => d.RegionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Address_Region");

            entity.HasMany(d => d.Couriers).WithMany(p => p.Addresses)
                .UsingEntity<Dictionary<string, object>>(
                    "CourierAddress",
                    r => r.HasOne<Courier>().WithMany()
                        .HasForeignKey("CourierId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CourierAddress_Courier"),
                    l => l.HasOne<Address>().WithMany()
                        .HasForeignKey("AddressId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CourierAddress_Address"),
                    j =>
                    {
                        j.HasKey("AddressId", "CourierId");
                        j.ToTable("CourierAddress", "crm");
                    });

            entity.HasMany(d => d.Retailers).WithMany(p => p.Addresses)
                .UsingEntity<Dictionary<string, object>>(
                    "RetailerAddress",
                    r => r.HasOne<Retailer>().WithMany()
                        .HasForeignKey("RetailerId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RetailerAddress_Retailer"),
                    l => l.HasOne<Address>().WithMany()
                        .HasForeignKey("AddressId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RetailerAddress_Address"),
                    j =>
                    {
                        j.HasKey("AddressId", "RetailerId");
                        j.ToTable("RetailerAddress", "crm");
                    });

            entity.HasMany(d => d.Suppliers).WithMany(p => p.Addresses)
                .UsingEntity<Dictionary<string, object>>(
                    "SupplierAddress",
                    r => r.HasOne<Supplier>().WithMany()
                        .HasForeignKey("SupplierId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_SupplierAddress_Supplier"),
                    l => l.HasOne<Address>().WithMany()
                        .HasForeignKey("AddressId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_SupplierAddress_Address"),
                    j =>
                    {
                        j.HasKey("AddressId", "SupplierId");
                        j.ToTable("SupplierAddress", "crm");
                    });

            entity.HasMany(d => d.Warehouses).WithMany(p => p.Addresses)
                .UsingEntity<Dictionary<string, object>>(
                    "WarehouseAddress",
                    r => r.HasOne<Warehouse>().WithMany()
                        .HasForeignKey("WarehouseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_WarehouseAddress_Warehouse"),
                    l => l.HasOne<Address>().WithMany()
                        .HasForeignKey("AddressId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_WarehouseAddress_Address"),
                    j =>
                    {
                        j.HasKey("AddressId", "WarehouseId");
                        j.ToTable("WarehouseAddress", "crm");
                    });
        });

        modelBuilder.Entity<AddressType>(entity =>
        {
            entity.ToTable("AddressType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<ApprovalEvidence>(entity =>
        {
            entity.ToTable("ApprovalEvidence", "wms");

            entity.HasIndex(e => e.ApprovalEvidenceStatusId, "IX_ApprovalEvidence_ApprovalEvidenceStatusId");

            entity.HasIndex(e => e.ApprovalHeaderId, "IX_ApprovalEvidence_ApprovalHeaderId");

            entity.HasIndex(e => e.ApprovalRequiredAuthId, "IX_ApprovalEvidence_ApprovalRequiredAuthId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.ActionRequestUrl).HasMaxLength(250);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.DigitalSignature).HasMaxLength(250);
            entity.Property(e => e.Note).HasMaxLength(250);

            entity.HasOne(d => d.ApprovalEvidenceStatus).WithMany(p => p.ApprovalEvidences)
                .HasForeignKey(d => d.ApprovalEvidenceStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApprovalEvidence_ApprovalEvidenceStatus");

            entity.HasOne(d => d.ApprovalHeader).WithMany(p => p.ApprovalEvidences)
                .HasForeignKey(d => d.ApprovalHeaderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApprovalEvidence_ApprovalHeader");

            entity.HasOne(d => d.ApprovalRequiredAuth).WithMany(p => p.ApprovalEvidences)
                .HasForeignKey(d => d.ApprovalRequiredAuthId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApprovalEvidence_ApprovalRequiredAuth");
        });

        modelBuilder.Entity<ApprovalEvidenceStatus>(entity =>
        {
            entity.ToTable("ApprovalEvidenceStatus", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<ApprovalEvidenceStatusChange>(entity =>
        {
            entity.ToTable("ApprovalEvidenceStatusChange", "wms");

            entity.HasIndex(e => e.ApprovalEvidenceId, "IX_ApprovalEvidenceStatusChange_ApprovalEvidenceId");

            entity.HasIndex(e => e.ApprovalEvidenceStatusId, "IX_ApprovalEvidenceStatusChange_ApprovalEvidenceStatusId");

            entity.HasIndex(e => e.ApprovalHeaderId, "IX_ApprovalEvidenceStatusChange_ApprovalHeaderId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Note).HasMaxLength(250);

            entity.HasOne(d => d.ApprovalEvidence).WithMany(p => p.ApprovalEvidenceStatusChanges)
                .HasForeignKey(d => d.ApprovalEvidenceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApprovalEvidenceStatusChange_ApprovalEvidence");

            entity.HasOne(d => d.ApprovalEvidenceStatus).WithMany(p => p.ApprovalEvidenceStatusChanges)
                .HasForeignKey(d => d.ApprovalEvidenceStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApprovalEvidenceStatusChange_ApprovalEvidenceStatus");

            entity.HasOne(d => d.ApprovalHeader).WithMany(p => p.ApprovalEvidenceStatusChanges)
                .HasForeignKey(d => d.ApprovalHeaderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApprovalEvidenceStatusChange_ApprovalHeader");
        });

        modelBuilder.Entity<ApprovalHeader>(entity =>
        {
            entity.ToTable("ApprovalHeader", "wms");

            entity.HasIndex(e => e.ApprovalTypeId, "IX_ApprovalHeader_ApprovalTypeId");

            entity.HasIndex(e => e.WarehouseId, "IX_ApprovalHeader_WarehouseId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);

            entity.HasOne(d => d.ApprovalType).WithMany(p => p.ApprovalHeaders)
                .HasForeignKey(d => d.ApprovalTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApprovalHeader_ApprovalType");

            entity.HasOne(d => d.Warehouse).WithMany(p => p.ApprovalHeaders)
                .HasForeignKey(d => d.WarehouseId)
                .HasConstraintName("FK_ApprovalHeader_Warehouse");
        });

        modelBuilder.Entity<ApprovalRequiredAuth>(entity =>
        {
            entity.ToTable("ApprovalRequiredAuth", "wms");

            entity.HasIndex(e => e.ApprovalHeaderId, "IX_ApprovalRequiredAuth_ApprovalHeaderId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.ApprovalHeader).WithMany(p => p.ApprovalRequiredAuths)
                .HasForeignKey(d => d.ApprovalHeaderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApprovalRequiredAuth_ApprovalHeader");
        });

        modelBuilder.Entity<ApprovalType>(entity =>
        {
            entity.ToTable("ApprovalType", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Barcode>(entity =>
        {
            entity.ToTable("Barcode", "wms");

            entity.HasIndex(e => e.BarcodeTypeId, "IX_Barcode_BarcodeTypeId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Value).HasMaxLength(250);

            entity.HasOne(d => d.BarcodeType).WithMany(p => p.Barcodes)
                .HasForeignKey(d => d.BarcodeTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Barcode_BarcodeType");

            entity.HasMany(d => d.Photos).WithMany(p => p.Barcodes)
                .UsingEntity<Dictionary<string, object>>(
                    "BarcodePhoto",
                    r => r.HasOne<Photo>().WithMany()
                        .HasForeignKey("PhotoId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BarcodePhoto_Photo"),
                    l => l.HasOne<Barcode>().WithMany()
                        .HasForeignKey("BarcodeId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BarcodePhoto_Barcode"),
                    j =>
                    {
                        j.HasKey("BarcodeId", "PhotoId");
                        j.ToTable("BarcodePhoto", "media");
                    });
        });

        modelBuilder.Entity<BarcodeType>(entity =>
        {
            entity.ToTable("BarcodeType", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CRMCase>(entity =>
        {
            entity.ToTable("CRMCase", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.ReferenceNo).HasMaxLength(50);

            entity.HasOne(d => d.CRMCasePriority).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCasePriorityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCase_CRMCasePriority");

            entity.HasOne(d => d.CRMCaseProblemType).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCaseProblemTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCase_CRMCaseProblemType");

            entity.HasOne(d => d.CRMCaseSource).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCaseSourceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCase_CRMCaseSource");

            entity.HasOne(d => d.CRMCaseStatus).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCaseStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCase_CRMCaseStatus");

            entity.HasOne(d => d.CRMCaseType).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCaseTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCase_CRMCaseType");

            entity.HasOne(d => d.Retailer).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.RetailerId)
                .HasConstraintName("FK_CRMCase_Retailer");
        });

        modelBuilder.Entity<CRMCaseAssignedToTeam>(entity =>
        {
            entity.HasKey(e => e.CRMCaseId).HasName("PK_CRMCaseAssignedToTeam_1");

            entity.ToTable("CRMCaseAssignedToTeam", "crm");

            entity.Property(e => e.CRMCaseId).ValueGeneratedNever();

            entity.HasOne(d => d.CRMCase).WithOne(p => p.CRMCaseAssignedToTeam)
                .HasForeignKey<CRMCaseAssignedToTeam>(d => d.CRMCaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseAssignedToTeam_CRMCase");

            entity.HasOne(d => d.CRMTeam).WithMany(p => p.CRMCaseAssignedToTeams)
                .HasForeignKey(d => d.CRMTeamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseAssignedToTeam_CRMTeam");
        });

        modelBuilder.Entity<CRMCaseAssignedToUser>(entity =>
        {
            entity.HasKey(e => e.CRMCaseId).HasName("PK_CRMCaseAssignedToUser_1");

            entity.ToTable("CRMCaseAssignedToUser", "crm");

            entity.Property(e => e.CRMCaseId).ValueGeneratedNever();

            entity.HasOne(d => d.CRMCase).WithOne(p => p.CRMCaseAssignedToUser)
                .HasForeignKey<CRMCaseAssignedToUser>(d => d.CRMCaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseAssignedToUser_CRMCase");

            entity.HasOne(d => d.User).WithMany(p => p.CRMCaseAssignedToUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseAssignedToUser_User");
        });

        modelBuilder.Entity<CRMCaseDocument>(entity =>
        {
            entity.HasKey(e => new { e.CRMCaseId, e.DocumentId }).HasName("PK_CRMCaseDocument_1");

            entity.ToTable("CRMCaseDocument", "doc");

            entity.HasOne(d => d.CRMCaseDocumentStatus).WithMany(p => p.CRMCaseDocuments)
                .HasForeignKey(d => d.CRMCaseDocumentStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseDocument_CRMCaseDocumentStatus");

            entity.HasOne(d => d.CRMCase).WithMany(p => p.CRMCaseDocuments)
                .HasForeignKey(d => d.CRMCaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseDocument_CRMCase");

            entity.HasOne(d => d.Document).WithMany(p => p.CRMCaseDocuments)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseDocument_Document");
        });

        modelBuilder.Entity<CRMCaseDocumentStatus>(entity =>
        {
            entity.ToTable("CRMCaseDocumentStatus", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CRMCaseNote>(entity =>
        {
            entity.ToTable("CRMCaseNote", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(150);

            entity.HasOne(d => d.CRMCase).WithMany(p => p.CRMCaseNotes)
                .HasForeignKey(d => d.CRMCaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseNote_CRMCase");
        });

        modelBuilder.Entity<CRMCasePriority>(entity =>
        {
            entity.ToTable("CRMCasePriority", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CRMCaseProblemType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_CRMProblemType");

            entity.ToTable("CRMCaseProblemType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CRMCaseSource>(entity =>
        {
            entity.ToTable("CRMCaseSource", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CRMCaseStatus>(entity =>
        {
            entity.ToTable("CRMCaseStatus", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CRMCaseStatusChange>(entity =>
        {
            entity.ToTable("CRMCaseStatusChange", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CRMCase).WithMany(p => p.CRMCaseStatusChanges)
                .HasForeignKey(d => d.CRMCaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseStatusChange_CRMCase");

            entity.HasOne(d => d.CRMCaseStatus).WithMany(p => p.CRMCaseStatusChanges)
                .HasForeignKey(d => d.CRMCaseStatusId)
                .HasConstraintName("FK_CRMCaseStatusChange_CRMCaseStatus");
        });

        modelBuilder.Entity<CRMCaseType>(entity =>
        {
            entity.ToTable("CRMCaseType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CRMTeam>(entity =>
        {
            entity.ToTable("CRMTeam", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description)
                .HasMaxLength(10)
                .IsFixedLength();

            entity.HasMany(d => d.Users).WithMany(p => p.CRMTeams)
                .UsingEntity<Dictionary<string, object>>(
                    "CRMTeamMember",
                    r => r.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CRMTeamMember_User"),
                    l => l.HasOne<CRMTeam>().WithMany()
                        .HasForeignKey("CRMTeamId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CRMTeamMember_CRMTeam"),
                    j =>
                    {
                        j.HasKey("CRMTeamId", "UserId").HasName("PK_CRMTeamMember_1");
                        j.ToTable("CRMTeamMember", "crm");
                    });
        });

        modelBuilder.Entity<CacheKey>(entity =>
        {
            entity.ToTable("CacheKey", "wms");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.KeyName).HasMaxLength(50);
            entity.Property(e => e.KeyValue).HasMaxLength(100);
        });

        modelBuilder.Entity<ContactDetail>(entity =>
        {
            entity.ToTable("ContactDetail", "crm");

            entity.HasIndex(e => e.ContactDetailTypeId, "IX_ContactDetail_ContactDetailTypeId");

            entity.HasIndex(e => e.ContactPersonId, "IX_ContactDetail_ContactPersonId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.ContactValue).HasMaxLength(150);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.ContactDetailType).WithMany(p => p.ContactDetails)
                .HasForeignKey(d => d.ContactDetailTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ContactDetail_ContactDetailType");

            entity.HasOne(d => d.ContactPerson).WithMany(p => p.ContactDetails)
                .HasForeignKey(d => d.ContactPersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ContactDetail_ContactPerson");
        });

        modelBuilder.Entity<ContactDetailType>(entity =>
        {
            entity.ToTable("ContactDetailType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<ContactPerson>(entity =>
        {
            entity.ToTable("ContactPerson", "crm");

            entity.HasIndex(e => e.ContactTypeId, "IX_ContactPerson_ContactTypeId");

            entity.HasIndex(e => e.DiscriminatorId, "IX_ContactPerson_DiscriminatorId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Designation)
                .HasMaxLength(100)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.Discriminator).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.Salutation).HasMaxLength(100);
            entity.Property(e => e.Surname).HasMaxLength(100);

            entity.HasOne(d => d.ContactType).WithMany(p => p.ContactPeople)
                .HasForeignKey(d => d.ContactTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ContactPerson_ContactType");

            entity.HasOne(d => d.Gender).WithMany(p => p.ContactPeople)
                .HasForeignKey(d => d.GenderId)
                .HasConstraintName("FK_ContactPerson_Gender");

            entity.HasMany(d => d.Couriers).WithMany(p => p.ContactPeople)
                .UsingEntity<Dictionary<string, object>>(
                    "CourierContactPerson",
                    r => r.HasOne<Courier>().WithMany()
                        .HasForeignKey("CourierId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CourierContactPerson_Courier"),
                    l => l.HasOne<ContactPerson>().WithMany()
                        .HasForeignKey("ContactPersonId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CourierContactPerson_ContactPerson"),
                    j =>
                    {
                        j.HasKey("ContactPersonId", "CourierId");
                        j.ToTable("CourierContactPerson", "crm");
                    });

            entity.HasMany(d => d.Retailers).WithMany(p => p.ContactPeople)
                .UsingEntity<Dictionary<string, object>>(
                    "RetailerContactPerson",
                    r => r.HasOne<Retailer>().WithMany()
                        .HasForeignKey("RetailerId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RetailerContactPerson_Retailer"),
                    l => l.HasOne<ContactPerson>().WithMany()
                        .HasForeignKey("ContactPersonId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RetailerContactPerson_ContactPerson"),
                    j =>
                    {
                        j.HasKey("ContactPersonId", "RetailerId");
                        j.ToTable("RetailerContactPerson", "crm");
                    });

            entity.HasMany(d => d.Suppliers).WithMany(p => p.ContactPeople)
                .UsingEntity<Dictionary<string, object>>(
                    "SupplierContactPerson",
                    r => r.HasOne<Supplier>().WithMany()
                        .HasForeignKey("SupplierId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_SupplierContactPerson_Supplier"),
                    l => l.HasOne<ContactPerson>().WithMany()
                        .HasForeignKey("ContactPersonId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_SupplierContactPerson_ContactPerson"),
                    j =>
                    {
                        j.HasKey("ContactPersonId", "SupplierId");
                        j.ToTable("SupplierContactPerson", "crm");
                    });

            entity.HasMany(d => d.Warehouses).WithMany(p => p.ContactPeople)
                .UsingEntity<Dictionary<string, object>>(
                    "WarehouseContactPerson",
                    r => r.HasOne<Warehouse>().WithMany()
                        .HasForeignKey("WarehouseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_WarehouseContactPerson_Warehouse"),
                    l => l.HasOne<ContactPerson>().WithMany()
                        .HasForeignKey("ContactPersonId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_WarehouseContactPerson_ContactPerson"),
                    j =>
                    {
                        j.HasKey("ContactPersonId", "WarehouseId").HasName("PK_WarehouseContactPerson_1");
                        j.ToTable("WarehouseContactPerson", "crm");
                    });
        });

        modelBuilder.Entity<ContactType>(entity =>
        {
            entity.ToTable("ContactType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.ToTable("Country", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.CultureInfo).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Courier>(entity =>
        {
            entity.ToTable("Courier", "wms");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CourierDriver>(entity =>
        {
            entity.ToTable("CourierDriver", "wms");

            entity.HasIndex(e => e.CourierId, "IX_CourierDriver_CourierId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CellNumber).HasMaxLength(50);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IdCardScan)
                .HasMaxLength(250)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.VehicleLicenseScan)
                .HasMaxLength(250)
                .HasDefaultValueSql("('')");

            entity.HasOne(d => d.Courier).WithMany(p => p.CourierDrivers)
                .HasForeignKey(d => d.CourierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourierDriver_Courier");
        });

        modelBuilder.Entity<CourierWarehouse>(entity =>
        {
            entity.HasKey(e => new { e.WarehouseId, e.CourierId, e.CourierDriverId }).HasName("PK_CourierWarehouse_1");

            entity.ToTable("CourierWarehouse", "wms");

            entity.HasOne(d => d.CourierDriver).WithMany(p => p.CourierWarehouses)
                .HasForeignKey(d => d.CourierDriverId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourierWarehouse_CourierDriver");

            entity.HasOne(d => d.Courier).WithMany(p => p.CourierWarehouses)
                .HasForeignKey(d => d.CourierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourierWarehouse_Courier");

            entity.HasOne(d => d.Warehouse).WithMany(p => p.CourierWarehouses)
                .HasForeignKey(d => d.WarehouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourierWarehouse_Warehouse");
        });

        modelBuilder.Entity<Device>(entity =>
        {
            entity.ToTable("Device", "mob");

            entity.HasIndex(e => e.DeviceStatusId, "IX_Device_DeviceStatusId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.MakeModel).HasMaxLength(150);
            entity.Property(e => e.PlatformVersion).HasMaxLength(150);
            entity.Property(e => e.SerialNo).HasMaxLength(150);

            entity.HasOne(d => d.DeviceStatus).WithMany(p => p.Devices)
                .HasForeignKey(d => d.DeviceStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Device_DeviceStatus");

            entity.HasMany(d => d.Users).WithMany(p => p.Devices)
                .UsingEntity<Dictionary<string, object>>(
                    "DeviceUser",
                    r => r.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_DeviceUser_User"),
                    l => l.HasOne<Device>().WithMany()
                        .HasForeignKey("DeviceId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_DeviceUser_Device"),
                    j =>
                    {
                        j.HasKey("DeviceId", "UserId");
                        j.ToTable("DeviceUser", "mob");
                        j.HasIndex(new[] { "UserId" }, "IX_DeviceUser_UserId");
                    });
        });

        modelBuilder.Entity<DeviceStatus>(entity =>
        {
            entity.ToTable("DeviceStatus", "mob");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.ToTable("Document", "doc");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.EncryptionSalt).HasDefaultValueSql("(newid())");
            entity.Property(e => e.FileName).HasMaxLength(100);
            entity.Property(e => e.HashSignature).HasMaxLength(150);
            entity.Property(e => e.MimeType).HasMaxLength(50);
            entity.Property(e => e.SourcedFrom).HasMaxLength(150);
            entity.Property(e => e.StorageDirectory).HasMaxLength(150);

            entity.HasOne(d => d.DocumentCategory).WithMany(p => p.Documents)
                .HasForeignKey(d => d.DocumentCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Document_DocumentCategory");

            entity.HasOne(d => d.DocumentType).WithMany(p => p.Documents)
                .HasForeignKey(d => d.DocumentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Document_DocumentType");

            entity.HasOne(d => d.UploadedByNavigation).WithMany(p => p.Documents)
                .HasForeignKey(d => d.UploadedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Document_User");
        });

        modelBuilder.Entity<DocumentBarcode>(entity =>
        {
            entity.HasKey(e => e.DocumentId);

            entity.ToTable("DocumentBarcode", "doc");

            entity.Property(e => e.DocumentId).ValueGeneratedNever();

            entity.HasOne(d => d.Barcode).WithMany(p => p.DocumentBarcodes)
                .HasForeignKey(d => d.BarcodeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DocumentBarcode_Barcode");

            entity.HasOne(d => d.Document).WithOne(p => p.DocumentBarcode)
                .HasForeignKey<DocumentBarcode>(d => d.DocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DocumentBarcode_Document");
        });

        modelBuilder.Entity<DocumentCategory>(entity =>
        {
            entity.ToTable("DocumentCategory", "doc");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<DocumentType>(entity =>
        {
            entity.ToTable("DocumentType", "doc");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<EventType>(entity =>
        {
            entity.ToTable("EventType", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Gender>(entity =>
        {
            entity.ToTable("Gender", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.ToTable("Inventory", "wms");

            entity.HasIndex(e => e.InventoryStatusId, "IX_Inventory_InventoryStatusId");

            entity.HasIndex(e => e.ProductId, "IX_Inventory_ProductId");

            entity.HasIndex(e => e.UOMId, "IX_Inventory_UOMId");

            entity.HasIndex(e => e.WarehouseId, "IX_Inventory_WarehouseId");

            entity.HasIndex(e => e.WarehouseLocationId, "IX_Inventory_WarehouseLocationId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.MaxStockLevel).HasDefaultValueSql("((1))");
            entity.Property(e => e.MinStockLevel).HasDefaultValueSql("((1))");
            entity.Property(e => e.Notes)
                .HasMaxLength(250)
                .IsFixedLength();
            entity.Property(e => e.QtyOnHand).HasDefaultValueSql("((1))");
            entity.Property(e => e.ReOrderLevel).HasDefaultValueSql("((1))");
            entity.Property(e => e.SerialNumber).HasMaxLength(150);

            entity.HasOne(d => d.InventoryStatus).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.InventoryStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inventory_InventoryStatus");

            entity.HasOne(d => d.Product).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inventory_Product");

            entity.HasOne(d => d.UOM).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.UOMId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inventory_UOM");

            entity.HasOne(d => d.Warehouse).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.WarehouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inventory_Warehouse");

            entity.HasOne(d => d.WarehouseLocation).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.WarehouseLocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inventory_WarehouseLocation");

            entity.HasMany(d => d.Photos).WithMany(p => p.Inventories)
                .UsingEntity<Dictionary<string, object>>(
                    "InventoryPhoto",
                    r => r.HasOne<Photo>().WithMany()
                        .HasForeignKey("PhotoId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_InventoryPhoto_Photo"),
                    l => l.HasOne<Inventory>().WithMany()
                        .HasForeignKey("InventoryId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_InventoryPhoto_Inventory"),
                    j =>
                    {
                        j.HasKey("InventoryId", "PhotoId");
                        j.ToTable("InventoryPhoto", "media");
                    });
        });

        modelBuilder.Entity<InventoryBarcode>(entity =>
        {
            entity.HasKey(e => e.InventoryId).HasName("PK_InventoryBarcode_1");

            entity.ToTable("InventoryBarcode", "wms");

            entity.HasIndex(e => e.BarcodeId, "IX_InventoryBarcode_BarcodeId");

            entity.Property(e => e.InventoryId).ValueGeneratedNever();

            entity.HasOne(d => d.Barcode).WithMany(p => p.InventoryBarcodes)
                .HasForeignKey(d => d.BarcodeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryBarcode_Barcode");

            entity.HasOne(d => d.Inventory).WithOne(p => p.InventoryBarcode)
                .HasForeignKey<InventoryBarcode>(d => d.InventoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryBarcode_Inventory");
        });

        modelBuilder.Entity<InventoryStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_InventoryStatus_1");

            entity.ToTable("InventoryStatus", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<JobCard>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_JobCard_1");

            entity.ToTable("JobCard", "crm");

            entity.HasIndex(e => e.AssignedToId, "IX_JobCard_AssignedToId");

            entity.HasIndex(e => e.CurrentStatusId, "IX_JobCard_CurrentStatusId");

            entity.HasIndex(e => e.JobCardTypeId, "IX_JobCard_JobCardTypeId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.AssignedTo).WithMany(p => p.JobCards)
                .HasForeignKey(d => d.AssignedToId)
                .HasConstraintName("FK_JobCard_User");

            entity.HasOne(d => d.CRMCase).WithMany(p => p.JobCards)
                .HasForeignKey(d => d.CRMCaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCard_CRMCase");

            entity.HasOne(d => d.CurrentStatus).WithMany(p => p.JobCards)
                .HasForeignKey(d => d.CurrentStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCard_JobCardStatus");

            entity.HasOne(d => d.JobCardType).WithMany(p => p.JobCards)
                .HasForeignKey(d => d.JobCardTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCard_JobCardType");

            entity.HasMany(d => d.Photos).WithMany(p => p.JobCards)
                .UsingEntity<Dictionary<string, object>>(
                    "JobCardPhoto",
                    r => r.HasOne<Photo>().WithMany()
                        .HasForeignKey("PhotoId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_JobCardPhoto_Photo"),
                    l => l.HasOne<JobCard>().WithMany()
                        .HasForeignKey("JobCardId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_JobCardPhoto_JobCard"),
                    j =>
                    {
                        j.HasKey("JobCardId", "PhotoId");
                        j.ToTable("JobCardPhoto", "media");
                    });

            entity.HasMany(d => d.StockTickets).WithMany(p => p.JobCards)
                .UsingEntity<Dictionary<string, object>>(
                    "JobCardStockTicket",
                    r => r.HasOne<StockTicket>().WithMany()
                        .HasForeignKey("StockTicketId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_JobCardStockTicket_StockTicket"),
                    l => l.HasOne<JobCard>().WithMany()
                        .HasForeignKey("JobCardId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_JobCardStockTicket_JobCard"),
                    j =>
                    {
                        j.HasKey("JobCardId", "StockTicketId");
                        j.ToTable("JobCardStockTicket", "wms");
                    });
        });

        modelBuilder.Entity<JobCardApproval>(entity =>
        {
            entity.HasKey(e => new { e.ApprovalHeaderId, e.ApprovalEvidenceId, e.JobCardId });

            entity.ToTable("JobCardApproval", "wms");

            entity.HasIndex(e => e.ApprovalEvidenceId, "IX_JobCardApproval_ApprovalEvidenceId");

            entity.HasIndex(e => e.JobCardId, "IX_JobCardApproval_JobCardId");

            entity.Property(e => e.JobCardId).HasDefaultValueSql("(newsequentialid())");

            entity.HasOne(d => d.ApprovalEvidence).WithMany(p => p.JobCardApprovals)
                .HasForeignKey(d => d.ApprovalEvidenceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardApproval_ApprovalEvidence");

            entity.HasOne(d => d.ApprovalHeader).WithMany(p => p.JobCardApprovals)
                .HasForeignKey(d => d.ApprovalHeaderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardApproval_JobCardApprovalHeader");

            entity.HasOne(d => d.JobCard).WithMany(p => p.JobCardApprovals)
                .HasForeignKey(d => d.JobCardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardApproval_JobCard");
        });

        modelBuilder.Entity<JobCardApprovalHeader>(entity =>
        {
            entity.HasKey(e => e.ApprovalHeaderId);

            entity.ToTable("JobCardApprovalHeader", "wms");

            entity.Property(e => e.ApprovalHeaderId).ValueGeneratedNever();

            entity.HasOne(d => d.ApprovalHeader).WithOne(p => p.JobCardApprovalHeader)
                .HasForeignKey<JobCardApprovalHeader>(d => d.ApprovalHeaderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardApprovalHeader_ApprovalHeader");
        });

        modelBuilder.Entity<JobCardCaseDetail>(entity =>
        {
            entity.HasKey(e => e.JobCardId);

            entity.ToTable("JobCardCaseDetail", "crm");

            entity.Property(e => e.JobCardId).ValueGeneratedNever();
            entity.Property(e => e.ProblemDescription)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.ProblemShortDescription)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.RetailerContactNumber).HasMaxLength(50);
            entity.Property(e => e.RetailerContactPerson).HasMaxLength(100);
            entity.Property(e => e.RetailerId).HasMaxLength(50);
            entity.Property(e => e.RetailerName).HasMaxLength(100);
            entity.Property(e => e.SalesRegionName).HasMaxLength(100);
            entity.Property(e => e.StoreManagerName).HasMaxLength(100);
            entity.Property(e => e.TeamName).HasMaxLength(100);

            entity.HasOne(d => d.JobCard).WithOne(p => p.JobCardCaseDetail)
                .HasForeignKey<JobCardCaseDetail>(d => d.JobCardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardCaseDetail_JobCard");
        });

        modelBuilder.Entity<JobCardOperatingTime>(entity =>
        {
            entity.HasKey(e => new { e.JobCardId, e.JobCardStatusId });

            entity.ToTable("JobCardOperatingTime", "crm");

            entity.Property(e => e.GPSCoOrdinates).HasMaxLength(50);
            entity.Property(e => e.OdometerReading).HasMaxLength(50);

            entity.HasOne(d => d.JobCard).WithMany(p => p.JobCardOperatingTimes)
                .HasForeignKey(d => d.JobCardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardOperatingTime_JobCard");

            entity.HasOne(d => d.JobCardStatus).WithMany(p => p.JobCardOperatingTimes)
                .HasForeignKey(d => d.JobCardStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardOperatingTime_JobCardStatus");
        });

        modelBuilder.Entity<JobCardStatus>(entity =>
        {
            entity.ToTable("JobCardStatus", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<JobCardStatusChange>(entity =>
        {
            entity.ToTable("JobCardStatusChange", "crm");

            entity.HasIndex(e => e.JobCardId, "IX_JobCardStatusChange_JobCardId");

            entity.HasIndex(e => e.JobCardStatusId, "IX_JobCardStatusChange_JobCardStatusId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.JobCard).WithMany(p => p.JobCardStatusChanges)
                .HasForeignKey(d => d.JobCardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardStatusChange_JobCard");

            entity.HasOne(d => d.JobCardStatus).WithMany(p => p.JobCardStatusChanges)
                .HasForeignKey(d => d.JobCardStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardStatusChange_JobCardStatus");
        });

        modelBuilder.Entity<JobCardType>(entity =>
        {
            entity.ToTable("JobCardType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.ToTable("Manufacturer", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<MobileWarehouse>(entity =>
        {
            entity.HasKey(e => new { e.WarehouseId, e.DeviceId });

            entity.ToTable("MobileWarehouse", "wms");

            entity.HasIndex(e => e.DeviceId, "IX_MobileWarehouse_DeviceId");

            entity.Property(e => e.WarehouseId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.VehicleRegistration).HasMaxLength(100);

            entity.HasOne(d => d.Device).WithMany(p => p.MobileWarehouses)
                .HasForeignKey(d => d.DeviceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MobileWarehouse_Device");

            entity.HasOne(d => d.User).WithMany(p => p.MobileWarehouses)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MobileWarehouse_User");

            entity.HasOne(d => d.Warehouse).WithMany(p => p.MobileWarehouses)
                .HasForeignKey(d => d.WarehouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MobileWarehouse_Warehouse");
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.ToTable("Person", "wms");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.HashedIDNumber).HasMaxLength(100);
            entity.Property(e => e.HashedPassportNo).HasMaxLength(100);
            entity.Property(e => e.Surname).HasMaxLength(100);
        });

        modelBuilder.Entity<Photo>(entity =>
        {
            entity.ToTable("Photo", "media");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.FileName).HasMaxLength(100);
            entity.Property(e => e.HashId).HasMaxLength(200);
            entity.Property(e => e.MimeType).HasMaxLength(50);
            entity.Property(e => e.ServerPath).HasMaxLength(200);
        });

        modelBuilder.Entity<PhotoTag>(entity =>
        {
            entity.ToTable("PhotoTag", "media");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Tag).HasMaxLength(50);

            entity.HasOne(d => d.Photo).WithMany(p => p.PhotoTags)
                .HasForeignKey(d => d.PhotoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PhotoTag_Photo");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Product", "wms");

            entity.HasIndex(e => e.ProductStatusId, "IX_Product_ProductStatusId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.CurrencyCode).HasMaxLength(5);
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.UnitPrice).HasDefaultValueSql("((0.00))");

            entity.HasOne(d => d.Manufacturer).WithMany(p => p.Products)
                .HasForeignKey(d => d.ManufacturerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Product_Manufacturer");

            entity.HasOne(d => d.ProductCategory).WithMany(p => p.Products)
                .HasForeignKey(d => d.ProductCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Product_ProductCategory");

            entity.HasOne(d => d.ProductClass).WithMany(p => p.Products)
                .HasForeignKey(d => d.ProductClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Product_ProductClass");

            entity.HasOne(d => d.ProductStatus).WithMany(p => p.Products)
                .HasForeignKey(d => d.ProductStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Product_ProductStatus");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Products)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Product_Supplier");

            entity.HasMany(d => d.Barcodes).WithMany(p => p.Products)
                .UsingEntity<Dictionary<string, object>>(
                    "ProductBarcode",
                    r => r.HasOne<Barcode>().WithMany()
                        .HasForeignKey("BarcodeId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_ProductBarcode_Barcode"),
                    l => l.HasOne<Product>().WithMany()
                        .HasForeignKey("ProductId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_ProductBarcode_Product"),
                    j =>
                    {
                        j.HasKey("ProductId", "BarcodeId");
                        j.ToTable("ProductBarcode", "wms");
                        j.HasIndex(new[] { "BarcodeId" }, "IX_ProductBarcode_BarcodeId");
                    });

            entity.HasMany(d => d.Photos).WithMany(p => p.Products)
                .UsingEntity<Dictionary<string, object>>(
                    "ProductPhoto",
                    r => r.HasOne<Photo>().WithMany()
                        .HasForeignKey("PhotoId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_ProductPhoto_Photo"),
                    l => l.HasOne<Product>().WithMany()
                        .HasForeignKey("ProductId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_ProductPhoto_Product"),
                    j =>
                    {
                        j.HasKey("ProductId", "PhotoId");
                        j.ToTable("ProductPhoto", "media");
                    });
        });

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.ToTable("ProductCategory", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<ProductClass>(entity =>
        {
            entity.ToTable("ProductClass", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<ProductStatus>(entity =>
        {
            entity.ToTable("ProductStatus", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<ProductType>(entity =>
        {
            entity.ToTable("ProductType", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Province>(entity =>
        {
            entity.ToTable("Province", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);

            entity.HasOne(d => d.Country).WithMany(p => p.Provinces)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Province_Country");
        });

        modelBuilder.Entity<PurchaseRequisition>(entity =>
        {
            entity.ToTable("PurchaseRequisition", "wms");

            entity.HasIndex(e => e.PurchaseRequisitionStatusId, "IX_PurchaseRequisition_PurchaseRequisitionStatusId");

            entity.HasIndex(e => e.SupplierId, "IX_PurchaseRequisition_SupplierId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Notes).HasMaxLength(250);

            entity.HasOne(d => d.PurchaseRequisitionStatus).WithMany(p => p.PurchaseRequisitions)
                .HasForeignKey(d => d.PurchaseRequisitionStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseRequisition_PurchaseRequisitionStatus");

            entity.HasOne(d => d.Supplier).WithMany(p => p.PurchaseRequisitions)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseRequisition_Supplier");
        });

        modelBuilder.Entity<PurchaseRequisitionApproval>(entity =>
        {
            entity.HasKey(e => new { e.ApprovalHeaderId, e.ApprovalEvidenceId, e.PurchaseRequisitionId });

            entity.ToTable("PurchaseRequisitionApproval", "wms");

            entity.HasIndex(e => e.ApprovalEvidenceId, "IX_PurchaseRequisitionApproval_ApprovalEvidenceId");

            entity.HasIndex(e => e.PurchaseRequisitionId, "IX_PurchaseRequisitionApproval_PurchaseRequisitionId");

            entity.Property(e => e.PurchaseRequisitionId).HasDefaultValueSql("(newsequentialid())");

            entity.HasOne(d => d.ApprovalEvidence).WithMany(p => p.PurchaseRequisitionApprovals)
                .HasForeignKey(d => d.ApprovalEvidenceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseRequisitionApproval_ApprovalEvidence");

            entity.HasOne(d => d.ApprovalHeader).WithMany(p => p.PurchaseRequisitionApprovals)
                .HasForeignKey(d => d.ApprovalHeaderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseRequisitionApproval_ApprovalHeader");

            entity.HasOne(d => d.PurchaseRequisition).WithMany(p => p.PurchaseRequisitionApprovals)
                .HasForeignKey(d => d.PurchaseRequisitionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseRequisitionApproval_PurchaseRequisition");
        });

        modelBuilder.Entity<PurchaseRequisitionApprovalHeader>(entity =>
        {
            entity.HasKey(e => e.ApprovalHeaderId);

            entity.ToTable("PurchaseRequisitionApprovalHeader", "wms");

            entity.Property(e => e.ApprovalHeaderId).ValueGeneratedNever();
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<PurchaseRequisitionItem>(entity =>
        {
            entity.ToTable("PurchaseRequisitionItem", "wms");

            entity.HasIndex(e => e.ProductId, "IX_PurchaseRequisitionItem_ProductId");

            entity.HasIndex(e => e.PurchaseRequisitionId, "IX_PurchaseRequisitionItem_PurchaseRequisitionId");

            entity.HasIndex(e => e.PurchaseRequisitionStatusId, "IX_PurchaseRequisitionItem_PurchaseRequisitionStatusId");

            entity.HasIndex(e => e.UOMId, "IX_PurchaseRequisitionItem_UOMId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.CurrencyCode).HasMaxLength(5);
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.SKU).HasMaxLength(50);
            entity.Property(e => e.UnitPrice).HasDefaultValueSql("((0.00))");

            entity.HasOne(d => d.Product).WithMany(p => p.PurchaseRequisitionItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseRequisitionItem_Product");

            entity.HasOne(d => d.PurchaseRequisition).WithMany(p => p.PurchaseRequisitionItems)
                .HasForeignKey(d => d.PurchaseRequisitionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseRequisitionItem_PurchaseRequisition");

            entity.HasOne(d => d.PurchaseRequisitionStatus).WithMany(p => p.PurchaseRequisitionItems)
                .HasForeignKey(d => d.PurchaseRequisitionStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseRequisitionItem_PurchaseRequisitionStatus");

            entity.HasOne(d => d.UOM).WithMany(p => p.PurchaseRequisitionItems)
                .HasForeignKey(d => d.UOMId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseRequisitionItem_UOM");
        });

        modelBuilder.Entity<PurchaseRequisitionStatus>(entity =>
        {
            entity.ToTable("PurchaseRequisitionStatus", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<PushNotification>(entity =>
        {
            entity.ToTable("PushNotification", "wms");

            entity.HasIndex(e => e.PushNotificationTypeId, "IX_PushNotification_PushNotificationTypeId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.MessageContent).HasMaxLength(250);
            entity.Property(e => e.MessageTitle).HasMaxLength(100);

            entity.HasOne(d => d.PushNotificationType).WithMany(p => p.PushNotifications)
                .HasForeignKey(d => d.PushNotificationTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PushNotification_PushNotificationType");
        });

        modelBuilder.Entity<PushNotificationType>(entity =>
        {
            entity.ToTable("PushNotificationType", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.ToTable("Question", "crm");

            entity.HasIndex(e => e.QuestionnaireId, "IX_Question_QuestionnaireId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(150);

            entity.HasOne(d => d.QuestionSection).WithMany(p => p.Questions)
                .HasForeignKey(d => d.QuestionSectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Question_QuestionSection");

            entity.HasOne(d => d.Questionnaire).WithMany(p => p.Questions)
                .HasForeignKey(d => d.QuestionnaireId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Question_Questionnaire");
        });

        modelBuilder.Entity<QuestionResponse>(entity =>
        {
            entity.ToTable("QuestionResponse", "crm");

            entity.HasIndex(e => e.QuestionId, "IX_QuestionResponse_QuestionId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(150);

            entity.HasOne(d => d.Question).WithMany(p => p.QuestionResponses)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuestionResponse_Question");

            entity.HasOne(d => d.QuestionnaireResponse).WithMany(p => p.QuestionResponses)
                .HasForeignKey(d => new { d.QuestionnaireId, d.JobCardId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuestionResponse_QuestionnaireResponse");
        });

        modelBuilder.Entity<QuestionSection>(entity =>
        {
            entity.ToTable("QuestionSection", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);

            entity.HasOne(d => d.Questionnaire).WithMany(p => p.QuestionSections)
                .HasForeignKey(d => d.QuestionnaireId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuestionSection_Questionnaire");
        });

        modelBuilder.Entity<Questionnaire>(entity =>
        {
            entity.ToTable("Questionnaire", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(150);

            entity.HasOne(d => d.JobCardType).WithMany(p => p.Questionnaires)
                .HasForeignKey(d => d.JobCardTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Questionnaire_JobCardType");
        });

        modelBuilder.Entity<QuestionnaireResponse>(entity =>
        {
            entity.HasKey(e => new { e.QuestionnaireId, e.JobCardId }).HasName("PK_QuestionnaireResponse_1");

            entity.ToTable("QuestionnaireResponse", "crm");

            entity.HasOne(d => d.JobCard).WithMany(p => p.QuestionnaireResponses)
                .HasForeignKey(d => d.JobCardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuestionnaireResponse_JobCard");

            entity.HasOne(d => d.Questionnaire).WithMany(p => p.QuestionnaireResponses)
                .HasForeignKey(d => d.QuestionnaireId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuestionnaireResponse_Questionnaire");
        });

        modelBuilder.Entity<QuestionnaireStatus>(entity =>
        {
            entity.ToTable("QuestionnaireStatus", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Region>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Region_1");

            entity.ToTable("Region", "crm");

            entity.HasIndex(e => e.CountryId, "IX_Region_CountryId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);

            entity.HasOne(d => d.Country).WithMany(p => p.Regions)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Region_Country");

            entity.HasOne(d => d.Province).WithMany(p => p.Regions)
                .HasForeignKey(d => d.ProvinceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Region_Province");
        });

        modelBuilder.Entity<Retailer>(entity =>
        {
            entity.ToTable("Retailer", "crm");

            entity.HasIndex(e => e.ReportToRetailerId, "IX_Retailer_ReportToRetailerId");

            entity.HasIndex(e => e.RetailerStatusId, "IX_Retailer_RetailerStatusId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.RetailerId).HasMaxLength(50);
            entity.Property(e => e.RetailerName).HasMaxLength(100);
            entity.Property(e => e.TradingAs)
                .HasMaxLength(150)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.Type).HasMaxLength(50);

            entity.HasOne(d => d.Region).WithMany(p => p.Retailers)
                .HasForeignKey(d => d.RegionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Retailer_Region");

            entity.HasOne(d => d.ReportToRetailer).WithMany(p => p.InverseReportToRetailer)
                .HasForeignKey(d => d.ReportToRetailerId)
                .HasConstraintName("FK_Retailer_Retailer");

            entity.HasOne(d => d.RetailerStatus).WithMany(p => p.Retailers)
                .HasForeignKey(d => d.RetailerStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Retailer_RetailerStatus");
        });

        modelBuilder.Entity<RetailerDocument>(entity =>
        {
            entity.HasKey(e => new { e.RetailerId, e.DocumentId });

            entity.ToTable("RetailerDocument", "doc");

            entity.HasOne(d => d.Document).WithMany(p => p.RetailerDocuments)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RetailerDocument_Document");

            entity.HasOne(d => d.Retailer).WithMany(p => p.RetailerDocuments)
                .HasForeignKey(d => d.RetailerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RetailerDocument_Retailer");
        });

        modelBuilder.Entity<RetailerInfo>(entity =>
        {
            entity.HasKey(e => e.RetailerId);

            entity.ToTable("RetailerInfo", "crm");

            entity.Property(e => e.RetailerId).ValueGeneratedNever();
            entity.Property(e => e.B2BChannelId).HasMaxLength(50);
            entity.Property(e => e.BusinessType).HasMaxLength(50);
            entity.Property(e => e.CashingType).HasMaxLength(50);
            entity.Property(e => e.ChainStoreNumber).HasMaxLength(50);
            entity.Property(e => e.CommissionClass).HasMaxLength(50);
            entity.Property(e => e.FinancialClass).HasMaxLength(50);
            entity.Property(e => e.TaxName)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.VatRegNumber)
                .HasMaxLength(100)
                .HasDefaultValueSql("('')");

            entity.HasOne(d => d.Retailer).WithOne(p => p.RetailerInfo)
                .HasForeignKey<RetailerInfo>(d => d.RetailerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RetailerInfo_Retailer");
        });

        modelBuilder.Entity<RetailerNote>(entity =>
        {
            entity.ToTable("RetailerNote", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(150);

            entity.HasOne(d => d.Retailer).WithMany(p => p.RetailerNotes)
                .HasForeignKey(d => d.RetailerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RetailerNote_Retailer");
        });

        modelBuilder.Entity<RetailerStatus>(entity =>
        {
            entity.ToTable("RetailerStatus", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<RetailerTeller>(entity =>
        {
            entity.ToTable("RetailerTeller", "crm");

            entity.HasIndex(e => e.RetailerId, "IX_RetailerTeller_RetailerId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.DefaultLangCode)
                .HasMaxLength(20)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.FinancialClass)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.TellerNumber).HasMaxLength(50);
            entity.Property(e => e.TellerType).HasMaxLength(20);
            entity.Property(e => e.TemplateName)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Retailer).WithMany(p => p.RetailerTellers)
                .HasForeignKey(d => d.RetailerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RetailerTeller_Retailer");
        });

        modelBuilder.Entity<RetailerTerminal>(entity =>
        {
            entity.ToTable("RetailerTerminal", "crm");

            entity.HasIndex(e => e.RetailerId, "IX_RetailerTerminal_RetailerId");

            entity.HasIndex(e => e.RetailerTellerId, "IX_RetailerTerminal_RetailerTellerId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CommisionClass)
                .HasMaxLength(20)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.DeviceType).HasMaxLength(50);
            entity.Property(e => e.FinancialClass)
                .HasMaxLength(20)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.TemplateName).HasMaxLength(50);
            entity.Property(e => e.TerminalNumber).HasMaxLength(50);

            entity.HasOne(d => d.Retailer).WithMany(p => p.RetailerTerminals)
                .HasForeignKey(d => d.RetailerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RetailerTerminal_Retailer");
        });

        modelBuilder.Entity<RetailerWarehouse>(entity =>
        {
            entity.HasKey(e => new { e.RetailerId, e.WarehouseId }).HasName("PK_RetailerWarehouse_1");

            entity.ToTable("RetailerWarehouse", "wms");

            entity.HasIndex(e => e.RetailerId, "IX_RetailerWarehouse_RetailerId");

            entity.HasOne(d => d.Retailer).WithMany(p => p.RetailerWarehouses)
                .HasForeignKey(d => d.RetailerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RetailerWarehouse_Retailer");

            entity.HasOne(d => d.Warehouse).WithMany(p => p.RetailerWarehouses)
                .HasForeignKey(d => d.WarehouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RetailerWarehouse_Warehouse");
        });

        modelBuilder.Entity<StockAdjustmentHeader>(entity =>
        {
            entity.ToTable("StockAdjustmentHeader", "wms");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.StockAdjustmentReason).WithMany(p => p.StockAdjustmentHeaders)
                .HasForeignKey(d => d.StockAdjustmentReasonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockAdjustmentHeader_StockAdjustmentReason");
        });

        modelBuilder.Entity<StockAdjustmentItem>(entity =>
        {
            entity.ToTable("StockAdjustmentItem", "wms");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Inventory).WithMany(p => p.StockAdjustmentItems)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockAdjustmentItem_Inventory");

            entity.HasOne(d => d.StockAdjustmentHeader).WithMany(p => p.StockAdjustmentItems)
                .HasForeignKey(d => d.StockAdjustmentHeaderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockAdjustmentItem_StockAdjustmentHeader");
        });

        modelBuilder.Entity<StockAdjustmentReason>(entity =>
        {
            entity.ToTable("StockAdjustmentReason", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<StockRequest>(entity =>
        {
            entity.ToTable("StockRequest", "wms");

            entity.HasIndex(e => e.StockRequestReasonId, "IX_StockRequest_StockRequestReasonId");

            entity.HasIndex(e => e.StockRequestStatusId, "IX_StockRequest_StockRequestStatusId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.StockRequestReasonOther)
                .HasMaxLength(250)
                .HasDefaultValueSql("('')");

            entity.HasOne(d => d.StockRequestReason).WithMany(p => p.StockRequests)
                .HasForeignKey(d => d.StockRequestReasonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockRequest_StockRequestReason");

            entity.HasOne(d => d.StockRequestStatus).WithMany(p => p.StockRequests)
                .HasForeignKey(d => d.StockRequestStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockRequest_StockRequestStatus");
        });

        modelBuilder.Entity<StockRequestItem>(entity =>
        {
            entity.ToTable("StockRequestItem", "wms");

            entity.HasIndex(e => e.ProductId, "IX_StockRequestItem_ProductId");

            entity.HasIndex(e => e.StockRequestId, "IX_StockRequestItem_StockRequestId");

            entity.HasIndex(e => e.StockRequestReasonId, "IX_StockRequestItem_StockRequestReasonId");

            entity.HasIndex(e => e.StockRequestStatusId, "IX_StockRequestItem_StockRequestStatusId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.StockRequestReasonOther)
                .HasMaxLength(250)
                .HasDefaultValueSql("('')");

            entity.HasOne(d => d.Product).WithMany(p => p.StockRequestItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockRequestItem_Product");

            entity.HasOne(d => d.StockRequest).WithMany(p => p.StockRequestItems)
                .HasForeignKey(d => d.StockRequestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockRequestItem_StockRequest");

            entity.HasOne(d => d.StockRequestReason).WithMany(p => p.StockRequestItems)
                .HasForeignKey(d => d.StockRequestReasonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockRequestItem_StockRequestReason");

            entity.HasOne(d => d.StockRequestStatus).WithMany(p => p.StockRequestItems)
                .HasForeignKey(d => d.StockRequestStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockRequestItem_StockRequestStatus");
        });

        modelBuilder.Entity<StockRequestReason>(entity =>
        {
            entity.ToTable("StockRequestReason", "wms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<StockRequestStatus>(entity =>
        {
            entity.ToTable("StockRequestStatus", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<StockTake>(entity =>
        {
            entity.ToTable("StockTake", "wms");

            entity.HasIndex(e => e.AccountingPeriodId, "IX_StockTake_AccountingPeriodId");

            entity.HasIndex(e => e.StockTakeStatusId, "IX_StockTake_StockTakeStatusId");

            entity.HasIndex(e => e.WarehouseId, "IX_StockTake_WarehouseId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);

            entity.HasOne(d => d.AccountingPeriod).WithMany(p => p.StockTakes)
                .HasForeignKey(d => d.AccountingPeriodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTake_AccountingPeriod");

            entity.HasOne(d => d.StockTakeStatus).WithMany(p => p.StockTakes)
                .HasForeignKey(d => d.StockTakeStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTake_StockTakeStatus");

            entity.HasOne(d => d.Warehouse).WithMany(p => p.StockTakes)
                .HasForeignKey(d => d.WarehouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTake_Warehouse");
        });

        modelBuilder.Entity<StockTakeApproval>(entity =>
        {
            entity.HasKey(e => new { e.ApprovalHeaderId, e.ApprovalEvidenceId, e.StockTakeId });

            entity.ToTable("StockTakeApproval", "wms");

            entity.HasIndex(e => e.ApprovalEvidenceId, "IX_StockTakeApproval_ApprovalEvidenceId");

            entity.HasIndex(e => e.StockTakeId, "IX_StockTakeApproval_StockTakeId");

            entity.Property(e => e.StockTakeId).HasDefaultValueSql("(newsequentialid())");

            entity.HasOne(d => d.ApprovalEvidence).WithMany(p => p.StockTakeApprovals)
                .HasForeignKey(d => d.ApprovalEvidenceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTakeApproval_ApprovalEvidence");

            entity.HasOne(d => d.ApprovalHeader).WithMany(p => p.StockTakeApprovals)
                .HasForeignKey(d => d.ApprovalHeaderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTakeApproval_ApprovalHeader");

            entity.HasOne(d => d.StockTake).WithMany(p => p.StockTakeApprovals)
                .HasForeignKey(d => d.StockTakeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTakeApproval_StockTake");
        });

        modelBuilder.Entity<StockTakeApprovalHeader>(entity =>
        {
            entity.HasKey(e => e.ApprovalHeaderId);

            entity.ToTable("StockTakeApprovalHeader", "wms");

            entity.Property(e => e.ApprovalHeaderId).ValueGeneratedNever();
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<StockTakeItem>(entity =>
        {
            entity.ToTable("StockTakeItem", "wms");

            entity.HasIndex(e => e.StockTakeId, "IX_StockTakeItem_StockTakeId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Inventory).WithMany(p => p.StockTakeItems)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTakeItem_Inventory");

            entity.HasOne(d => d.StockTake).WithMany(p => p.StockTakeItems)
                .HasForeignKey(d => d.StockTakeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTakeItem_StockTake");

            entity.HasOne(d => d.StockTakeItemStatus).WithMany(p => p.StockTakeItems)
                .HasForeignKey(d => d.StockTakeItemStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTakeItem_StockTakeItemStatus");
        });

        modelBuilder.Entity<StockTakeItemStatus>(entity =>
        {
            entity.ToTable("StockTakeItemStatus", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<StockTakeStatus>(entity =>
        {
            entity.ToTable("StockTakeStatus", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<StockTicket>(entity =>
        {
            entity.ToTable("StockTicket", "wms");

            entity.HasIndex(e => e.FromWarehouseId, "IX_StockTicket_FromWarehouseId");

            entity.HasIndex(e => e.StockTicketStatusId, "IX_StockTicket_StockTicketStatusId");

            entity.HasIndex(e => e.StockTicketTypeId, "IX_StockTicket_StockTicketTypeId");

            entity.HasIndex(e => e.ToWarehouseId, "IX_StockTicket_ToWarehouseId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.HashId).HasMaxLength(50);
            entity.Property(e => e.Notes)
                .HasMaxLength(250)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.TicketNo).HasMaxLength(150);
            entity.Property(e => e.TrackingNo).HasMaxLength(100);

            entity.HasOne(d => d.FromWarehouse).WithMany(p => p.StockTicketFromWarehouses)
                .HasForeignKey(d => d.FromWarehouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicket_FromWarehouse");

            entity.HasOne(d => d.StockTicketStatus).WithMany(p => p.StockTickets)
                .HasForeignKey(d => d.StockTicketStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicket_StockTicketStatus");

            entity.HasOne(d => d.StockTicketType).WithMany(p => p.StockTickets)
                .HasForeignKey(d => d.StockTicketTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicket_StockTicketType");

            entity.HasOne(d => d.ToWarehouse).WithMany(p => p.StockTicketToWarehouses)
                .HasForeignKey(d => d.ToWarehouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicket_ToWarehouse");

            entity.HasMany(d => d.Photos).WithMany(p => p.StockTickets)
                .UsingEntity<Dictionary<string, object>>(
                    "StockTicketPhoto",
                    r => r.HasOne<Photo>().WithMany()
                        .HasForeignKey("PhotoId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_StockTicketPhoto_Photo"),
                    l => l.HasOne<StockTicket>().WithMany()
                        .HasForeignKey("StockTicketId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_StockTicketPhoto_StockTicket"),
                    j =>
                    {
                        j.HasKey("StockTicketId", "PhotoId");
                        j.ToTable("StockTicketPhoto", "media");
                    });
        });

        modelBuilder.Entity<StockTicketApproval>(entity =>
        {
            entity.HasKey(e => new { e.ApprovalHeaderId, e.ApprovalEvidenceId, e.StockTicketId }).HasName("PK_StockTicketApproval_1");

            entity.ToTable("StockTicketApproval", "wms");

            entity.HasIndex(e => e.ApprovalEvidenceId, "IX_StockTicketApproval_ApprovalEvidenceId");

            entity.HasIndex(e => e.StockTicketId, "IX_StockTicketApproval_StockTicketId");

            entity.Property(e => e.StockTicketId).HasDefaultValueSql("(newsequentialid())");

            entity.HasOne(d => d.ApprovalEvidence).WithMany(p => p.StockTicketApprovals)
                .HasForeignKey(d => d.ApprovalEvidenceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketApproval_ApprovalEvidence");

            entity.HasOne(d => d.ApprovalHeader).WithMany(p => p.StockTicketApprovals)
                .HasForeignKey(d => d.ApprovalHeaderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketApproval_StockTicketApprovalHeader");

            entity.HasOne(d => d.StockTicket).WithMany(p => p.StockTicketApprovals)
                .HasForeignKey(d => d.StockTicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketApproval_StockTicket");
        });

        modelBuilder.Entity<StockTicketApprovalHeader>(entity =>
        {
            entity.HasKey(e => e.ApprovalHeaderId);

            entity.ToTable("StockTicketApprovalHeader", "wms");

            entity.Property(e => e.ApprovalHeaderId).ValueGeneratedNever();

            entity.HasOne(d => d.ApprovalHeader).WithOne(p => p.StockTicketApprovalHeader)
                .HasForeignKey<StockTicketApprovalHeader>(d => d.ApprovalHeaderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketApprovalHeader_ApprovalHeader");

            entity.HasOne(d => d.StockTicketType).WithMany(p => p.StockTicketApprovalHeaders)
                .HasForeignKey(d => d.StockTicketTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketApprovalHeader_StockTicketType");
        });

        modelBuilder.Entity<StockTicketItem>(entity =>
        {
            entity.ToTable("StockTicketItem", "wms");

            entity.HasIndex(e => e.InventoryId, "IX_StockTicketItem_InventoryId");

            entity.HasIndex(e => e.StockTicketId, "IX_StockTicketItem_StockTicketId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Notes)
                .HasMaxLength(250)
                .HasDefaultValueSql("('')");

            entity.HasOne(d => d.Inventory).WithMany(p => p.StockTicketItems)
                .HasForeignKey(d => d.InventoryId)
                .HasConstraintName("FK_StockTicketItem_Inventory");

            entity.HasOne(d => d.StockTicket).WithMany(p => p.StockTicketItems)
                .HasForeignKey(d => d.StockTicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketItem_StockTicket");

            entity.HasOne(d => d.StockTicketItemStatus).WithMany(p => p.StockTicketItems)
                .HasForeignKey(d => d.StockTicketItemStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketItem_StockTicketItemStatus");
        });

        modelBuilder.Entity<StockTicketItemStatus>(entity =>
        {
            entity.ToTable("StockTicketItemStatus", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<StockTicketStatus>(entity =>
        {
            entity.ToTable("StockTicketStatus", "wms");

            entity.HasIndex(e => e.StockTicketTypeId, "IX_StockTicketStatus_StockTicketTypeId");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);

            entity.HasOne(d => d.StockTicketType).WithMany(p => p.StockTicketStatuses)
                .HasForeignKey(d => d.StockTicketTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketStatus_StockTicketType");
        });

        modelBuilder.Entity<StockTicketStatusChange>(entity =>
        {
            entity.ToTable("StockTicketStatusChange", "wms");

            entity.HasIndex(e => e.StockTicketId, "IX_StockTicketStatusChange_StockTicketId");

            entity.HasIndex(e => e.StockTicketStatusId, "IX_StockTicketStatusChange_StockTicketStatusId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.StockTicket).WithMany(p => p.StockTicketStatusChanges)
                .HasForeignKey(d => d.StockTicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketStatusChange_StockTicket");

            entity.HasOne(d => d.StockTicketStatus).WithMany(p => p.StockTicketStatusChanges)
                .HasForeignKey(d => d.StockTicketStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketStatusChange_StockTicketStatus");
        });

        modelBuilder.Entity<StockTicketType>(entity =>
        {
            entity.ToTable("StockTicketType", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<StockTicketWorkflow>(entity =>
        {
            entity.HasKey(e => e.WorkflowId);

            entity.ToTable("StockTicketWorkflow", "wms");

            entity.Property(e => e.WorkflowId).ValueGeneratedNever();
            entity.Property(e => e.Action).HasMaxLength(50);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.StepName).HasMaxLength(50);

            entity.HasOne(d => d.FromStatus).WithMany(p => p.StockTicketWorkflowFromStatuses)
                .HasForeignKey(d => d.FromStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketWorkflow_StockTicketStatus");

            entity.HasOne(d => d.StockTicketType).WithMany(p => p.StockTicketWorkflows)
                .HasForeignKey(d => d.StockTicketTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketWorkflow_StockTicketType");

            entity.HasOne(d => d.ToStatus).WithMany(p => p.StockTicketWorkflowToStatuses)
                .HasForeignKey(d => d.ToStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketWorkflow_StockTicketStatus1");

            entity.HasOne(d => d.Warehouse).WithMany(p => p.StockTicketWorkflows)
                .HasForeignKey(d => d.WarehouseId)
                .HasConstraintName("FK_StockTicketWorkflow_Warehouse");

            entity.HasOne(d => d.Workflow).WithOne(p => p.StockTicketWorkflow)
                .HasForeignKey<StockTicketWorkflow>(d => d.WorkflowId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketWorkflow_Workflow");
        });

        modelBuilder.Entity<StockTransaction>(entity =>
        {
            entity.ToTable("StockTransaction", "wms");

            entity.HasIndex(e => e.StockTicketId, "IX_StockTransaction_StockTicketId");

            entity.HasIndex(e => e.WareHouseId, "IX_StockTransaction_WareHouseId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.StockTicket).WithMany(p => p.StockTransactions)
                .HasForeignKey(d => d.StockTicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTransaction_StockTicket");

            entity.HasOne(d => d.WareHouse).WithMany(p => p.StockTransactions)
                .HasForeignKey(d => d.WareHouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTransaction_Warehouse");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.ToTable("Supplier", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<SupplierDocument>(entity =>
        {
            entity.HasKey(e => new { e.SupplierId, e.DocumentId });

            entity.ToTable("SupplierDocument", "doc");

            entity.HasOne(d => d.Document).WithMany(p => p.SupplierDocuments)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierDocument_Document");

            entity.HasOne(d => d.Supplier).WithMany(p => p.SupplierDocuments)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierDocument_Supplier");
        });

        modelBuilder.Entity<UOM>(entity =>
        {
            entity.ToTable("UOM", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User", "wms");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.ApprovalWeight).HasDefaultValueSql("((0.00))");
            entity.Property(e => e.CellNo).HasMaxLength(50);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Department).HasMaxLength(50);
            entity.Property(e => e.EMail).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(150);
            entity.Property(e => e.HashedIDNumber).HasMaxLength(150);
            entity.Property(e => e.LastName).HasMaxLength(150);

            entity.HasOne(d => d.UserType).WithMany(p => p.Users)
                .HasForeignKey(d => d.UserTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_UserType");
        });

        modelBuilder.Entity<UserType>(entity =>
        {
            entity.ToTable("UserType", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.ToTable("Warehouse", "wms");

            entity.HasIndex(e => e.WarehouseTypeId, "IX_Warehouse_WarehouseTypeId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.GPSLocation).HasMaxLength(200);
            entity.Property(e => e.Notes).HasMaxLength(200);

            entity.HasOne(d => d.ParentWarehouse).WithMany(p => p.InverseParentWarehouse)
                .HasForeignKey(d => d.ParentWarehouseId)
                .HasConstraintName("FK_Warehouse_Warehouse");

            entity.HasOne(d => d.Region).WithMany(p => p.Warehouses)
                .HasForeignKey(d => d.RegionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Warehouse_Region");

            entity.HasOne(d => d.WarehouseType).WithMany(p => p.Warehouses)
                .HasForeignKey(d => d.WarehouseTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Warehouse_WarehouseType");

            entity.HasMany(d => d.Users).WithMany(p => p.Warehouses)
                .UsingEntity<Dictionary<string, object>>(
                    "WarehouseManager",
                    r => r.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_WarehouseManager_User"),
                    l => l.HasOne<Warehouse>().WithMany()
                        .HasForeignKey("WarehouseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_WarehouseManager_Warehouse"),
                    j =>
                    {
                        j.HasKey("WarehouseId", "UserId");
                        j.ToTable("WarehouseManager", "wms");
                    });
        });

        modelBuilder.Entity<WarehouseBarcode>(entity =>
        {
            entity.HasKey(e => new { e.WarehouseId, e.BarcodeId }).HasName("PK_WarehouseBarcode_1");

            entity.ToTable("WarehouseBarcode", "wms");

            entity.HasIndex(e => e.BarcodeId, "IX_WarehouseBarcode_BarcodeId");

            entity.HasOne(d => d.Barcode).WithMany(p => p.WarehouseBarcodes)
                .HasForeignKey(d => d.BarcodeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WarehouseBarcode_Barcode");

            entity.HasOne(d => d.Warehouse).WithMany(p => p.WarehouseBarcodes)
                .HasForeignKey(d => d.WarehouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WarehouseBarcode_Warehouse");
        });

        modelBuilder.Entity<WarehouseCertificate>(entity =>
        {
            entity.ToTable("WarehouseCertificate", "wms");

            entity.HasIndex(e => e.WarehouseId, "IX_WarehouseCertificate_WarehouseId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CertContent).HasMaxLength(250);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.FriendlyName).HasMaxLength(200);
            entity.Property(e => e.Thumbprint).HasMaxLength(250);
            entity.Property(e => e.ValidFrom).HasColumnType("datetime");
            entity.Property(e => e.ValidTo).HasColumnType("datetime");

            entity.HasOne(d => d.Warehouse).WithMany(p => p.WarehouseCertificates)
                .HasForeignKey(d => d.WarehouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WarehouseCertificate_Warehouse");
        });

        modelBuilder.Entity<WarehouseDocument>(entity =>
        {
            entity.HasKey(e => e.WarehouseId);

            entity.ToTable("WarehouseDocument", "doc");

            entity.Property(e => e.WarehouseId).ValueGeneratedNever();

            entity.HasOne(d => d.Document).WithMany(p => p.WarehouseDocuments)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WarehouseDocument_Document");

            entity.HasOne(d => d.DocumentNavigation).WithMany(p => p.WarehouseDocuments)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WarehouseDocument_Warehouse");
        });

        modelBuilder.Entity<WarehouseLocation>(entity =>
        {
            entity.ToTable("WarehouseLocation", "wms");

            entity.HasIndex(e => e.WarehouseId, "IX_WarehouseLocation_WarehouseId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.BinNumber).HasMaxLength(50);
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.Store).HasMaxLength(150);

            entity.HasOne(d => d.Warehouse).WithMany(p => p.WarehouseLocations)
                .HasForeignKey(d => d.WarehouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WarehouseLocation_Warehouse");
        });

        modelBuilder.Entity<WarehouseLocationBarcode>(entity =>
        {
            entity.HasKey(e => e.WarehouseLocationId).HasName("PK_WarehouseLocationBarcode_1");

            entity.ToTable("WarehouseLocationBarcode", "wms");

            entity.HasIndex(e => e.BarcodeId, "IX_WarehouseLocationBarcode_BarcodeId");

            entity.Property(e => e.WarehouseLocationId).ValueGeneratedNever();

            entity.HasOne(d => d.Barcode).WithMany(p => p.WarehouseLocationBarcodes)
                .HasForeignKey(d => d.BarcodeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WarehouseLocationBarcode_Barcode");

            entity.HasOne(d => d.WarehouseLocation).WithOne(p => p.WarehouseLocationBarcode)
                .HasForeignKey<WarehouseLocationBarcode>(d => d.WarehouseLocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WarehouseLocationBarcode_WarehouseLocation1");
        });

        modelBuilder.Entity<WarehouseNotification>(entity =>
        {
            entity.ToTable("WarehouseNotification", "wms");

            entity.HasIndex(e => e.EventTypeId, "IX_WarehouseNotification_EventTypeId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.EventType).WithMany(p => p.WarehouseNotifications)
                .HasForeignKey(d => d.EventTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WarehouseNotification_EventType");
        });

        modelBuilder.Entity<WarehouseType>(entity =>
        {
            entity.ToTable("WarehouseType", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Workflow>(entity =>
        {
            entity.ToTable("Workflow", "wms");

            entity.HasIndex(e => e.WorkflowTypeId, "IX_Workflow_WorkflowTypeId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.WorkflowStatus).WithMany(p => p.Workflows)
                .HasForeignKey(d => d.WorkflowStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Workflow_WorkflowStatus");

            entity.HasOne(d => d.WorkflowType).WithMany(p => p.Workflows)
                .HasForeignKey(d => d.WorkflowTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Workflow_WorkflowType");
        });

        modelBuilder.Entity<WorkflowStatus>(entity =>
        {
            entity.ToTable("WorkflowStatus", "wms");

            entity.HasIndex(e => e.WorkflowTypeId, "IX_WorkflowStatus_WorkflowTypeId");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);

            entity.HasOne(d => d.WorkflowType).WithMany(p => p.WorkflowStatuses)
                .HasForeignKey(d => d.WorkflowTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkflowStatus_WorkflowType");
        });

        modelBuilder.Entity<WorkflowType>(entity =>
        {
            entity.ToTable("WorkflowType", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
