using System;
using System.Collections.Generic;
using BuildingBlocks.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace OMS.WMS.Data;

public partial class OMSWMSDbContext : DbContext
{
    public OMSWMSDbContext(DbContextOptions<OMSWMSDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AccountingPeriod> AccountingPeriods { get; set; }

    public virtual DbSet<Address> Addresses { get; set; }

    public virtual DbSet<AddressAudit> AddressAudits { get; set; }

    public virtual DbSet<AddressType> AddressTypes { get; set; }

    public virtual DbSet<Approval> Approvals { get; set; }

    public virtual DbSet<ApprovalConfig> ApprovalConfigs { get; set; }

    public virtual DbSet<ApprovalEvidenceStatus> ApprovalEvidenceStatuses { get; set; }

    public virtual DbSet<ApprovalPerson> ApprovalPeople { get; set; }

    public virtual DbSet<ApprovalType> ApprovalTypes { get; set; }

    public virtual DbSet<B2BChannel> B2BChannels { get; set; }

    public virtual DbSet<Bank> Banks { get; set; }

    public virtual DbSet<BankAccountType> BankAccountTypes { get; set; }

    public virtual DbSet<BankBranch> BankBranches { get; set; }

    public virtual DbSet<Barcode> Barcodes { get; set; }

    public virtual DbSet<BarcodeType> BarcodeTypes { get; set; }

    public virtual DbSet<BusinessCategory> BusinessCategories { get; set; }

    public virtual DbSet<BusinessDay> BusinessDays { get; set; }

    public virtual DbSet<CRMCase> CRMCases { get; set; }

    public virtual DbSet<CRMCaseAssignedToTeam> CRMCaseAssignedToTeams { get; set; }

    public virtual DbSet<CRMCaseAssignedToUser> CRMCaseAssignedToUsers { get; set; }

    public virtual DbSet<CRMCaseAudit> CRMCaseAudits { get; set; }

    public virtual DbSet<CRMCaseCategory> CRMCaseCategories { get; set; }

    public virtual DbSet<CRMCaseChannel> CRMCaseChannels { get; set; }

    public virtual DbSet<CRMCaseClassification> CRMCaseClassifications { get; set; }

    public virtual DbSet<CRMCaseClassificationCategoryRequestType> CRMCaseClassificationCategoryRequestTypes { get; set; }

    public virtual DbSet<CRMCaseClassificationChannelCategory> CRMCaseClassificationChannelCategories { get; set; }

    public virtual DbSet<CRMCaseClassificationReporterTypeChannel> CRMCaseClassificationReporterTypeChannels { get; set; }

    public virtual DbSet<CRMCaseDocument> CRMCaseDocuments { get; set; }

    public virtual DbSet<CRMCaseDocumentStatus> CRMCaseDocumentStatuses { get; set; }

    public virtual DbSet<CRMCaseNote> CRMCaseNotes { get; set; }

    public virtual DbSet<CRMCasePriority> CRMCasePriorities { get; set; }

    public virtual DbSet<CRMCaseProblemReason> CRMCaseProblemReasons { get; set; }

    public virtual DbSet<CRMCaseProblemType> CRMCaseProblemTypes { get; set; }

    public virtual DbSet<CRMCaseReporterType> CRMCaseReporterTypes { get; set; }

    public virtual DbSet<CRMCaseRequestType> CRMCaseRequestTypes { get; set; }

    public virtual DbSet<CRMCaseResolutionType> CRMCaseResolutionTypes { get; set; }

    public virtual DbSet<CRMCaseServiceRequestCategoryMap> CRMCaseServiceRequestCategoryMaps { get; set; }

    public virtual DbSet<CRMCaseServiceType> CRMCaseServiceTypes { get; set; }

    public virtual DbSet<CRMCaseSource> CRMCaseSources { get; set; }

    public virtual DbSet<CRMCaseStatus> CRMCaseStatuses { get; set; }

    public virtual DbSet<CRMCaseStatusChange> CRMCaseStatusChanges { get; set; }

    public virtual DbSet<CRMCaseType> CRMCaseTypes { get; set; }

    public virtual DbSet<CRMCaseWorkflow> CRMCaseWorkflows { get; set; }

    public virtual DbSet<CRMCaseWorkflowAction> CRMCaseWorkflowActions { get; set; }

    public virtual DbSet<CRMTeam> CRMTeams { get; set; }

    public virtual DbSet<CacheKey> CacheKeys { get; set; }

    public virtual DbSet<CallCycle> CallCycles { get; set; }

    public virtual DbSet<CallCycleRoute> CallCycleRoutes { get; set; }

    public virtual DbSet<CashingType> CashingTypes { get; set; }

    public virtual DbSet<CommissionClass> CommissionClasses { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<CompanyApprovalEntity> CompanyApprovalEntities { get; set; }

    public virtual DbSet<CompanyApprovalEvidence> CompanyApprovalEvidences { get; set; }

    public virtual DbSet<CompanyApprovalEvidenceStatusChange> CompanyApprovalEvidenceStatusChanges { get; set; }

    public virtual DbSet<CompanyApprovalHeader> CompanyApprovalHeaders { get; set; }

    public virtual DbSet<CompanyAudit> CompanyAudits { get; set; }

    public virtual DbSet<CompanyBankDetail> CompanyBankDetails { get; set; }

    public virtual DbSet<CompanyBankDetailAudit> CompanyBankDetailAudits { get; set; }

    public virtual DbSet<CompanyBusinessHour> CompanyBusinessHours { get; set; }

    public virtual DbSet<CompanyBusinessHoursAudit> CompanyBusinessHoursAudits { get; set; }

    public virtual DbSet<CompanyDeltaSynch> CompanyDeltaSynches { get; set; }

    public virtual DbSet<CompanyDocument> CompanyDocuments { get; set; }

    public virtual DbSet<CompanyDocumentAudit> CompanyDocumentAudits { get; set; }

    public virtual DbSet<CompanyStatus> CompanyStatuses { get; set; }

    public virtual DbSet<CompanyStatusChange> CompanyStatusChanges { get; set; }

    public virtual DbSet<CompanyType> CompanyTypes { get; set; }

    public virtual DbSet<CompanyWorkflow> CompanyWorkflows { get; set; }

    public virtual DbSet<CompanyWorkflowAction> CompanyWorkflowActions { get; set; }

    public virtual DbSet<ContactDetail> ContactDetails { get; set; }

    public virtual DbSet<ContactDetailAudit> ContactDetailAudits { get; set; }

    public virtual DbSet<ContactDetailType> ContactDetailTypes { get; set; }

    public virtual DbSet<ContactType> ContactTypes { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Courier> Couriers { get; set; }

    public virtual DbSet<CourierDriver> CourierDrivers { get; set; }

    public virtual DbSet<Currency> Currencies { get; set; }

    public virtual DbSet<DailyStartEndTime> DailyStartEndTimes { get; set; }

    public virtual DbSet<Designation> Designations { get; set; }

    public virtual DbSet<Device> Devices { get; set; }

    public virtual DbSet<DeviceStatus> DeviceStatuses { get; set; }

    public virtual DbSet<District> Districts { get; set; }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<DocumentAudit> DocumentAudits { get; set; }

    public virtual DbSet<DocumentBarcode> DocumentBarcodes { get; set; }

    public virtual DbSet<DocumentCategory> DocumentCategories { get; set; }

    public virtual DbSet<DocumentType> DocumentTypes { get; set; }

    public virtual DbSet<EmailLog> EmailLogs { get; set; }

    public virtual DbSet<EventType> EventTypes { get; set; }

    public virtual DbSet<ExportHistory> ExportHistories { get; set; }

    public virtual DbSet<FinancialClass> FinancialClasses { get; set; }

    public virtual DbSet<FleetType> FleetTypes { get; set; }

    public virtual DbSet<FuelType> FuelTypes { get; set; }

    public virtual DbSet<Gender> Genders { get; set; }

    public virtual DbSet<GroupOption> GroupOptions { get; set; }

    public virtual DbSet<ITCRiskType> ITCRiskTypes { get; set; }

    public virtual DbSet<Inventory> Inventories { get; set; }

    public virtual DbSet<InventoryAudit> InventoryAudits { get; set; }

    public virtual DbSet<InventoryBarcode> InventoryBarcodes { get; set; }

    public virtual DbSet<InventoryStatus> InventoryStatuses { get; set; }

    public virtual DbSet<InventoryWarehouseLocation> InventoryWarehouseLocations { get; set; }

    public virtual DbSet<JobCard> JobCards { get; set; }

    public virtual DbSet<JobCardActivity> JobCardActivities { get; set; }

    public virtual DbSet<JobCardActivityItem> JobCardActivityItems { get; set; }

    public virtual DbSet<JobCardActivityItemResponse> JobCardActivityItemResponses { get; set; }

    public virtual DbSet<JobCardActivityItemResponseDocument> JobCardActivityItemResponseDocuments { get; set; }

    public virtual DbSet<JobCardActivityResponse> JobCardActivityResponses { get; set; }

    public virtual DbSet<JobCardActivitySection> JobCardActivitySections { get; set; }

    public virtual DbSet<JobCardActivityStatus> JobCardActivityStatuses { get; set; }

    public virtual DbSet<JobCardActivityWorkflow> JobCardActivityWorkflows { get; set; }

    public virtual DbSet<JobCardActivityWorkflowAction> JobCardActivityWorkflowActions { get; set; }

    public virtual DbSet<JobCardApproval> JobCardApprovals { get; set; }

    public virtual DbSet<JobCardApprovalHeader> JobCardApprovalHeaders { get; set; }

    public virtual DbSet<JobCardAudit> JobCardAudits { get; set; }

    public virtual DbSet<JobCardCaseDetail> JobCardCaseDetails { get; set; }

    public virtual DbSet<JobCardDocument> JobCardDocuments { get; set; }

    public virtual DbSet<JobCardOperatingTime> JobCardOperatingTimes { get; set; }

    public virtual DbSet<JobCardResolutionType1> JobCardResolutionType1s { get; set; }

    public virtual DbSet<JobCardResolutionType2> JobCardResolutionType2s { get; set; }

    public virtual DbSet<JobCardResolutionType3> JobCardResolutionType3s { get; set; }

    public virtual DbSet<JobCardStatus> JobCardStatuses { get; set; }

    public virtual DbSet<JobCardStatusChange> JobCardStatusChanges { get; set; }

    public virtual DbSet<JobCardType> JobCardTypes { get; set; }

    public virtual DbSet<JobCardWorkflow> JobCardWorkflows { get; set; }

    public virtual DbSet<JobCardWorkflowAction> JobCardWorkflowActions { get; set; }

    public virtual DbSet<KeyAccountOption> KeyAccountOptions { get; set; }

    public virtual DbSet<Language> Languages { get; set; }

    public virtual DbSet<LicenceStatus> LicenceStatuses { get; set; }

    public virtual DbSet<LicenceType> LicenceTypes { get; set; }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<OnlineType> OnlineTypes { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<OrderStatus> OrderStatuses { get; set; }

    public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }

    public virtual DbSet<Person> People { get; set; }

    public virtual DbSet<PersonAudit> PersonAudits { get; set; }

    public virtual DbSet<Photo> Photos { get; set; }

    public virtual DbSet<PhotoTag> PhotoTags { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductCategory> ProductCategories { get; set; }

    public virtual DbSet<ProductClass> ProductClasses { get; set; }

    public virtual DbSet<ProductStatus> ProductStatuses { get; set; }

    public virtual DbSet<ProductType> ProductTypes { get; set; }

    public virtual DbSet<Province> Provinces { get; set; }

    public virtual DbSet<PublicHoliday> PublicHolidays { get; set; }

    public virtual DbSet<PushNotification> PushNotifications { get; set; }

    public virtual DbSet<PushNotificationType> PushNotificationTypes { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<QuestionResponse> QuestionResponses { get; set; }

    public virtual DbSet<QuestionSection> QuestionSections { get; set; }

    public virtual DbSet<Questionnaire> Questionnaires { get; set; }

    public virtual DbSet<QuestionnaireResponse> QuestionnaireResponses { get; set; }

    public virtual DbSet<QuestionnaireStatus> QuestionnaireStatuses { get; set; }

    public virtual DbSet<Region> Regions { get; set; }

    public virtual DbSet<RetailerMaster> RetailerMasters { get; set; }

    public virtual DbSet<RetailerNote> RetailerNotes { get; set; }

    public virtual DbSet<RetailerProfile> RetailerProfiles { get; set; }

    public virtual DbSet<RetailerProfileAudit> RetailerProfileAudits { get; set; }

    public virtual DbSet<RetailerStatus> RetailerStatuses { get; set; }

    public virtual DbSet<RetailerTeller> RetailerTellers { get; set; }

    public virtual DbSet<RetailerTellerAudit> RetailerTellerAudits { get; set; }

    public virtual DbSet<RetailerTerminal> RetailerTerminals { get; set; }

    public virtual DbSet<RetailerTerminalAudit> RetailerTerminalAudits { get; set; }

    public virtual DbSet<RetailerType> RetailerTypes { get; set; }

    public virtual DbSet<Route> Routes { get; set; }

    public virtual DbSet<SalesArea> SalesAreas { get; set; }

    public virtual DbSet<SequenceNumber> SequenceNumbers { get; set; }

    public virtual DbSet<StockAdjustmentHeader> StockAdjustmentHeaders { get; set; }

    public virtual DbSet<StockAdjustmentItem> StockAdjustmentItems { get; set; }

    public virtual DbSet<StockAdjustmentReason> StockAdjustmentReasons { get; set; }

    public virtual DbSet<StockAudit> StockAudits { get; set; }

    public virtual DbSet<StockAuditItem> StockAuditItems { get; set; }

    public virtual DbSet<StockAuditStatus> StockAuditStatuses { get; set; }

    public virtual DbSet<StockAuditStatusChange> StockAuditStatusChanges { get; set; }

    public virtual DbSet<StockAuditType> StockAuditTypes { get; set; }

    public virtual DbSet<StockTake> StockTakes { get; set; }

    public virtual DbSet<StockTakeApproval> StockTakeApprovals { get; set; }

    public virtual DbSet<StockTakeApprovalHeader> StockTakeApprovalHeaders { get; set; }

    public virtual DbSet<StockTakeItem> StockTakeItems { get; set; }

    public virtual DbSet<StockTakeItemStatus> StockTakeItemStatuses { get; set; }

    public virtual DbSet<StockTakeStatus> StockTakeStatuses { get; set; }

    public virtual DbSet<StockTicket> StockTickets { get; set; }

    public virtual DbSet<StockTicketApprovalEvidence> StockTicketApprovalEvidences { get; set; }

    public virtual DbSet<StockTicketApprovalEvidenceChange> StockTicketApprovalEvidenceChanges { get; set; }

    public virtual DbSet<StockTicketApprovalHeader> StockTicketApprovalHeaders { get; set; }

    public virtual DbSet<StockTicketDocument> StockTicketDocuments { get; set; }

    public virtual DbSet<StockTicketItem> StockTicketItems { get; set; }

    public virtual DbSet<StockTicketItemStatus> StockTicketItemStatuses { get; set; }

    public virtual DbSet<StockTicketStatus> StockTicketStatuses { get; set; }

    public virtual DbSet<StockTicketStatusChange> StockTicketStatusChanges { get; set; }

    public virtual DbSet<StockTicketType> StockTicketTypes { get; set; }

    public virtual DbSet<StockTicketWorkflow> StockTicketWorkflows { get; set; }

    public virtual DbSet<StockTicketWorkflowAction> StockTicketWorkflowActions { get; set; }

    public virtual DbSet<StockTransaction> StockTransactions { get; set; }

    public virtual DbSet<StoreType> StoreTypes { get; set; }

    public virtual DbSet<Suburb> Suburbs { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<TbldberrorLog> TbldberrorLogs { get; set; }

    public virtual DbSet<TellerSST> TellerSSTs { get; set; }

    public virtual DbSet<TellerType> TellerTypes { get; set; }

    public virtual DbSet<TemplateName> TemplateNames { get; set; }

    public virtual DbSet<TerminalType> TerminalTypes { get; set; }

    public virtual DbSet<Title> Titles { get; set; }

    public virtual DbSet<UOM> UOMs { get; set; }

    public virtual DbSet<UOMCategory> UOMCategories { get; set; }

    public virtual DbSet<UserProfile> UserProfiles { get; set; }

    public virtual DbSet<VATType> VATTypes { get; set; }

    public virtual DbSet<Vehicle> Vehicles { get; set; }

    public virtual DbSet<VehicleAllocation> VehicleAllocations { get; set; }

    public virtual DbSet<VehicleFuel> VehicleFuels { get; set; }

    public virtual DbSet<VehicleRepair> VehicleRepairs { get; set; }

    public virtual DbSet<VehicleReturn> VehicleReturns { get; set; }

    public virtual DbSet<VehicleStatus> VehicleStatuses { get; set; }

    public virtual DbSet<WHTClass> WHTClasses { get; set; }

    public virtual DbSet<WHTType> WHTTypes { get; set; }

    public virtual DbSet<Warehouse> Warehouses { get; set; }

    public virtual DbSet<WarehouseBarcode> WarehouseBarcodes { get; set; }

    public virtual DbSet<WarehouseCertificate> WarehouseCertificates { get; set; }

    public virtual DbSet<WarehouseLocation> WarehouseLocations { get; set; }

    public virtual DbSet<WarehouseLocationBarcode> WarehouseLocationBarcodes { get; set; }

    public virtual DbSet<WarehouseNotification> WarehouseNotifications { get; set; }

    public virtual DbSet<WarehouseType> WarehouseTypes { get; set; }

    public virtual DbSet<Workflow> Workflows { get; set; }

    public virtual DbSet<WorkflowType> WorkflowTypes { get; set; }

    public virtual DbSet<vwFleetManagement> vwFleetManagements { get; set; }

    public virtual DbSet<vw_IDS_Person> vw_IDS_People { get; set; }

    public virtual DbSet<VehicleFuelSlipDocument> VehicleFuelSlipDocuments { get; set; }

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

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.GPSCoOrdinates)
                .HasMaxLength(100)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.IsPrimary).HasDefaultValueSql("((0))");
            entity.Property(e => e.Line1).HasMaxLength(200);
            entity.Property(e => e.Line2).HasMaxLength(100);
            entity.Property(e => e.Line3).HasMaxLength(100);
            entity.Property(e => e.Line4)
                .HasMaxLength(100)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.PostalCode)
                .HasMaxLength(20)
                .HasDefaultValueSql("('')");

            entity.HasOne(d => d.AddressType).WithMany(p => p.Addresses)
                .HasForeignKey(d => d.AddressTypeId)
                .HasConstraintName("FK_Address_AddressType");

            entity.HasOne(d => d.Company).WithMany(p => p.Addresses)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Address_Company");

            entity.HasOne(d => d.Person).WithMany(p => p.Addresses)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_Address_Person");

            entity.HasOne(d => d.Province).WithMany(p => p.Addresses)
                .HasForeignKey(d => d.ProvinceId)
                .HasConstraintName("FK_Address_Province");

            entity.HasOne(d => d.SalesArea).WithMany(p => p.Addresses)
                .HasForeignKey(d => d.SalesAreaId)
                .HasConstraintName("FK_Address_SalesArea");
        });

        modelBuilder.Entity<AddressAudit>(entity =>
        {
            entity.HasKey(e => e.HistoryId);

            entity.ToTable("AddressAudit", "history");

            entity.Property(e => e.HistoryId).ValueGeneratedNever();
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.GPSCoOrdinates).HasMaxLength(100);
            entity.Property(e => e.Line1).HasMaxLength(200);
            entity.Property(e => e.Line2).HasMaxLength(100);
            entity.Property(e => e.Line3).HasMaxLength(100);
            entity.Property(e => e.Line4).HasMaxLength(100);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
        });

        modelBuilder.Entity<AddressType>(entity =>
        {
            entity.ToTable("AddressType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Approval>(entity =>
        {
            entity.ToTable("Approval", "wrkflw");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);

            entity.HasOne(d => d.ApprovalType).WithMany(p => p.Approvals)
                .HasForeignKey(d => d.ApprovalTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Approval_ApprovalType");

            entity.HasOne(d => d.WorkflowType).WithMany(p => p.Approvals)
                .HasForeignKey(d => d.WorkflowTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Approval_WorkflowType");
        });

        modelBuilder.Entity<ApprovalConfig>(entity =>
        {
            entity.ToTable("ApprovalConfig", "wrkflw");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Approval).WithMany(p => p.ApprovalConfigs)
                .HasForeignKey(d => d.ApprovalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApprovalConfig_Approval");
        });

        modelBuilder.Entity<ApprovalEvidenceStatus>(entity =>
        {
            entity.ToTable("ApprovalEvidenceStatus", "wrkflw");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<ApprovalPerson>(entity =>
        {
            entity.ToTable("ApprovalPerson", "wrkflw");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Approval).WithMany(p => p.ApprovalPeople)
                .HasForeignKey(d => d.ApprovalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApprovalPerson_Approval");

            entity.HasOne(d => d.Person).WithMany(p => p.ApprovalPeople)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApprovalPerson_Person");

            entity.HasOne(d => d.Warehouse).WithMany(p => p.ApprovalPeople)
                .HasForeignKey(d => d.WarehouseID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApprovalPerson_Warehouse");
        });

        modelBuilder.Entity<ApprovalType>(entity =>
        {
            entity.ToTable("ApprovalType", "wrkflw");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<B2BChannel>(entity =>
        {
            entity.ToTable("B2BChannel");

            entity.Property(e => e.Code).HasMaxLength(10);
            entity.Property(e => e.Created).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.Modified).HasColumnType("datetime");
        });

        modelBuilder.Entity<Bank>(entity =>
        {
            entity.ToTable("Bank", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<BankAccountType>(entity =>
        {
            entity.ToTable("BankAccountType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<BankBranch>(entity =>
        {
            entity.ToTable("BankBranch", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);

            entity.HasOne(d => d.Bank).WithMany(p => p.BankBranches)
                .HasForeignKey(d => d.BankId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BankBranch_Bank");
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

        modelBuilder.Entity<BusinessCategory>(entity =>
        {
            entity.ToTable("BusinessCategory", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<BusinessDay>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Days");

            entity.ToTable("BusinessDay", "crm");

            entity.Property(e => e.Created)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasDefaultValueSql("('00000000-0000-0000-0000-000000000000')");
            entity.Property(e => e.Day)
                .HasMaxLength(100)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.Modified).HasColumnType("datetime");
        });

        modelBuilder.Entity<CRMCase>(entity =>
        {
            entity.ToTable("CRMCase", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CRMCaseProblemReasonOther).HasMaxLength(50);
            entity.Property(e => e.CRMCaseProblemTypeOther)
                .HasMaxLength(100)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.CRMCaseRequestTypeOther).HasMaxLength(100);
            entity.Property(e => e.CRMCaseResolutionTypeOther).HasMaxLength(50);
            entity.Property(e => e.CompanyContactPersonOther).HasMaxLength(100);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.CustReferenceNo)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.CustomerContactNumber).HasMaxLength(20);
            entity.Property(e => e.CustomerFullName).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.MTTCLS).HasDefaultValueSql("((0.00))");
            entity.Property(e => e.MTTRES).HasDefaultValueSql("((0.00))");
            entity.Property(e => e.MTTRSLV).HasDefaultValueSql("((0.00))");
            entity.Property(e => e.MTTVRFY).HasDefaultValueSql("((0.00))");
            entity.Property(e => e.PlayerFullName).HasMaxLength(50);
            entity.Property(e => e.PlayerMSISDNNo).HasMaxLength(20);
            entity.Property(e => e.ProblemDetail).HasMaxLength(300);
            entity.Property(e => e.ReferenceNo).HasMaxLength(50);
            entity.Property(e => e.ReportedByContactNumber).HasMaxLength(20);
            entity.Property(e => e.ReportedByFullName).HasMaxLength(50);

            entity.HasOne(d => d.CRMCaseCategory).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCaseCategoryId)
                .HasConstraintName("FK_CRMCase_CRMCaseCategory");

            entity.HasOne(d => d.CRMCaseChannel).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCaseChannelId)
                .HasConstraintName("FK_CRMCase_CRMCaseChannel");

            entity.HasOne(d => d.CRMCasePriority).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCasePriorityId)
                .HasConstraintName("FK_CRMCase_CRMCasePriority");

            entity.HasOne(d => d.CRMCaseProblemReason).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCaseProblemReasonId)
                .HasConstraintName("FK_CRMCase_CRMCaseProblemReason");

            entity.HasOne(d => d.CRMCaseProblemType).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCaseProblemTypeId)
                .HasConstraintName("FK_CRMCase_CRMCaseProblemType");

            entity.HasOne(d => d.CRMCaseReporterType).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCaseReporterTypeId)
                .HasConstraintName("FK_CRMCase_CRMCaseReporterType");

            entity.HasOne(d => d.CRMCaseRequestType).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCaseRequestTypeId)
                .HasConstraintName("FK_CRMCase_CRMCaseRequestType");

            entity.HasOne(d => d.CRMCaseResolutionType).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCaseResolutionTypeId)
                .HasConstraintName("FK_CRMCase_CRMCaseResolutionType");

            entity.HasOne(d => d.CRMCaseServiceType).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCaseServiceTypeId)
                .HasConstraintName("FK_CRMCase_CRMCaseServiceType");

            entity.HasOne(d => d.CRMCaseSource).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCaseSourceId)
                .HasConstraintName("FK_CRMCase_CRMCaseSource");

            entity.HasOne(d => d.CRMCaseStatus).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCaseStatusId)
                .HasConstraintName("FK_CRMCase_CRMCaseStatus");

            entity.HasOne(d => d.CRMCaseType).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CRMCaseTypeId)
                .HasConstraintName("FK_CRMCase_CRMCaseType");

            entity.HasOne(d => d.CompanyAddress).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CompanyAddressId)
                .HasConstraintName("FK_CRMCase_Address");

            entity.HasOne(d => d.CompanyContactPerson).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CompanyContactPersonId)
                .HasConstraintName("FK_CRMCase_Person");

            entity.HasOne(d => d.Company).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_CRMCase_Company");

            entity.HasOne(d => d.Region).WithMany(p => p.CRMCases)
                .HasForeignKey(d => d.RegionId)
                .HasConstraintName("FK_CRMCase_Region");
        });

        modelBuilder.Entity<CRMCaseAssignedToTeam>(entity =>
        {
            entity.HasKey(e => e.CRMCaseId);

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

            entity.HasOne(d => d.Person).WithMany(p => p.CRMCaseAssignedToUsers)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseAssignedToUser_Person");
        });

        modelBuilder.Entity<CRMCaseAudit>(entity =>
        {
            entity.HasKey(e => e.HistoryId);

            entity.ToTable("CRMCaseAudit", "history");

            entity.Property(e => e.HistoryId).ValueGeneratedNever();
            entity.Property(e => e.CRMCaseProblemReasonOther).HasMaxLength(50);
            entity.Property(e => e.CRMCaseProblemTypeOther).HasMaxLength(100);
            entity.Property(e => e.CRMCaseResolutionTypeOther).HasMaxLength(50);
            entity.Property(e => e.CustReferenceNo).HasMaxLength(50);
            entity.Property(e => e.CustomerContactNumber).HasMaxLength(20);
            entity.Property(e => e.CustomerFullName).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.PlayerContactNumber).HasMaxLength(20);
            entity.Property(e => e.PlayerFullName).HasMaxLength(50);
            entity.Property(e => e.ProblemDetail).HasMaxLength(300);
            entity.Property(e => e.ReferenceNo).HasMaxLength(50);
            entity.Property(e => e.ReportedByContactNumber).HasMaxLength(20);
            entity.Property(e => e.ReportedByFullName).HasMaxLength(50);
        });

        modelBuilder.Entity<CRMCaseCategory>(entity =>
        {
            entity.ToTable("CRMCaseCategory", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);

            entity.HasOne(d => d.Channel).WithMany(p => p.CRMCaseCategories)
                .HasForeignKey(d => d.ChannelId)
                .HasConstraintName("FK_CRMCaseCategory_CRMCaseChannel");
        });

        modelBuilder.Entity<CRMCaseChannel>(entity =>
        {
            entity.ToTable("CRMCaseChannel", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.ViewTemplate).HasMaxLength(50);

            entity.HasOne(d => d.DefaultCRMTeam).WithMany(p => p.CRMCaseChannels)
                .HasForeignKey(d => d.DefaultCRMTeamId)
                .HasConstraintName("FK_CRMCaseChannel_CRMTeam");
        });

        modelBuilder.Entity<CRMCaseClassification>(entity =>
        {
            entity.HasKey(e => new { e.CaseReporterTypeId, e.CaseRequestTypeId, e.CaseCategoryId, e.CaseChannelId });

            entity.ToTable("CRMCaseClassification", "crm");

            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CaseCategory).WithMany(p => p.CRMCaseClassifications)
                .HasForeignKey(d => d.CaseCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseClassification_CRMCaseCategory");

            entity.HasOne(d => d.CaseChannel).WithMany(p => p.CRMCaseClassifications)
                .HasForeignKey(d => d.CaseChannelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseClassification_CRMCaseChannel");

            entity.HasOne(d => d.CaseReporterType).WithMany(p => p.CRMCaseClassifications)
                .HasForeignKey(d => d.CaseReporterTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseClassification_CRMCaseReporterType");

            entity.HasOne(d => d.CaseRequestType).WithMany(p => p.CRMCaseClassifications)
                .HasForeignKey(d => d.CaseRequestTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseClassification_CRMCaseRequestType");

            entity.HasOne(d => d.JobCardType).WithMany(p => p.CRMCaseClassifications)
                .HasForeignKey(d => d.JobCardTypeId)
                .HasConstraintName("FK_CRMCaseClassification_JobCardType");
        });

        modelBuilder.Entity<CRMCaseClassificationCategoryRequestType>(entity =>
        {
            entity.HasKey(e => new { e.CaseCategoryId, e.CaseRequestTypeId });

            entity.ToTable("CRMCaseClassificationCategoryRequestType", "crm");

            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CaseCategory).WithMany(p => p.CRMCaseClassificationCategoryRequestTypes)
                .HasForeignKey(d => d.CaseCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseClassificationCategoryRequestType_CRMCaseCategory");

            entity.HasOne(d => d.CaseRequestType).WithMany(p => p.CRMCaseClassificationCategoryRequestTypes)
                .HasForeignKey(d => d.CaseRequestTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseClassificationCategoryRequestType_CRMCaseRequestType");

            entity.HasOne(d => d.JobCardType).WithMany(p => p.CRMCaseClassificationCategoryRequestTypes)
                .HasForeignKey(d => d.JobCardTypeId)
                .HasConstraintName("FK_CRMCaseClassificationCategoryRequestType_JobCardType");
        });

        modelBuilder.Entity<CRMCaseClassificationChannelCategory>(entity =>
        {
            entity.HasKey(e => new { e.ChannelId, e.CaseCategoryId });

            entity.ToTable("CRMCaseClassificationChannelCategory", "crm");

            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CaseCategory).WithMany(p => p.CRMCaseClassificationChannelCategories)
                .HasForeignKey(d => d.CaseCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseClassificationChannelCategory_CRMCaseCategory");

            entity.HasOne(d => d.Channel).WithMany(p => p.CRMCaseClassificationChannelCategories)
                .HasForeignKey(d => d.ChannelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseClassificationChannelCategory_CRMCaseChannel");
        });

        modelBuilder.Entity<CRMCaseClassificationReporterTypeChannel>(entity =>
        {
            entity.HasKey(e => new { e.ReporterTypeId, e.ChannelId });

            entity.ToTable("CRMCaseClassificationReporterTypeChannel", "crm");

            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Channel).WithMany(p => p.CRMCaseClassificationReporterTypeChannels)
                .HasForeignKey(d => d.ChannelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseClassificationReporterTypeChannel_CRMCaseChannel");

            entity.HasOne(d => d.ReporterType).WithMany(p => p.CRMCaseClassificationReporterTypeChannels)
                .HasForeignKey(d => d.ReporterTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseClassificationReporterTypeChannel_CRMCaseReporterType");
        });

        modelBuilder.Entity<CRMCaseDocument>(entity =>
        {
            entity.HasKey(e => new { e.CRMCaseId, e.DocumentId }).HasName("PK_CRMCaseDocument_1");

            entity.ToTable("CRMCaseDocument", "crm");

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

        modelBuilder.Entity<CRMCaseProblemReason>(entity =>
        {
            entity.ToTable("CRMCaseProblemReason", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CRMCaseProblemType>(entity =>
        {
            entity.ToTable("CRMCaseProblemType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CRMCaseReporterType>(entity =>
        {
            entity.ToTable("CRMCaseReporterType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CRMCaseRequestType>(entity =>
        {
            entity.ToTable("CRMCaseRequestType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);

            entity.HasOne(d => d.CaseCategory).WithMany(p => p.CRMCaseRequestTypes)
                .HasForeignKey(d => d.CaseCategoryId)
                .HasConstraintName("FK_CRMCaseRequestType_CRMCaseCategory");

            entity.HasOne(d => d.JobCardType).WithMany(p => p.CRMCaseRequestTypes)
                .HasForeignKey(d => d.JobCardTypeId)
                .HasConstraintName("FK_CRMCaseRequestType_JobCardType");
        });

        modelBuilder.Entity<CRMCaseResolutionType>(entity =>
        {
            entity.ToTable("CRMCaseResolutionType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CRMCaseServiceRequestCategoryMap>(entity =>
        {
            entity.ToTable("CRMCaseServiceRequestCategoryMap", "crm");

            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CRMCaseCategory).WithMany(p => p.CRMCaseServiceRequestCategoryMaps)
                .HasForeignKey(d => d.CRMCaseCategoryId)
                .HasConstraintName("FK_CRMCaseServiceRequestCategoryMap_CRMCaseCategory");

            entity.HasOne(d => d.CRMCaseRequestType).WithMany(p => p.CRMCaseServiceRequestCategoryMaps)
                .HasForeignKey(d => d.CRMCaseRequestTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseServiceRequestCategoryMap_CRMCaseRequestType");

            entity.HasOne(d => d.CRMCaseServiceType).WithMany(p => p.CRMCaseServiceRequestCategoryMaps)
                .HasForeignKey(d => d.CRMCaseServiceTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseServiceRequestCategoryMap_CRMCaseServiceType");
        });

        modelBuilder.Entity<CRMCaseServiceType>(entity =>
        {
            entity.ToTable("CRMCaseServiceType", "crm");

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
            entity.HasKey(e => e.Id).HasName("PK_CRMCaseStatusChange_1");

            entity.ToTable("CRMCaseStatusChange", "crm");

            entity.Property(e => e.Comment).HasMaxLength(150);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.AssignedToUser).WithMany(p => p.CRMCaseStatusChanges)
                .HasForeignKey(d => d.AssignedToUserId)
                .HasConstraintName("FK_CRMCaseStatusChange_Person");

            entity.HasOne(d => d.CRMCase).WithMany(p => p.CRMCaseStatusChanges)
                .HasForeignKey(d => d.CRMCaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseStatusChange_CRMCase");

            entity.HasOne(d => d.CRMCaseStatus).WithMany(p => p.CRMCaseStatusChanges)
                .HasForeignKey(d => d.CRMCaseStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseStatusChange_CRMCaseStatus");
            
            //*****Manual Added relationship to the IDS Users View****
            entity.HasOne(d => d.ActionedByPerson).WithMany()
                .HasForeignKey(d => d.CreatedBy)
                .HasPrincipalKey(p => p.ids_usr_sub)
                .HasConstraintName("FK_CRMCaseStatusChange_ActionedByPerson");

        });

        modelBuilder.Entity<CRMCaseType>(entity =>
        {
            entity.ToTable("CRMCaseType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CRMCaseWorkflow>(entity =>
        {
            entity.ToTable("CRMCaseWorkflow", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.ExtendedActionTypeHandler).HasMaxLength(150);
            entity.Property(e => e.ProcessTypeCode).HasMaxLength(20);
            entity.Property(e => e.RequireApproval)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.TypicalRoleType).HasMaxLength(50);

            entity.HasOne(d => d.CRMCaseType).WithMany(p => p.CRMCaseWorkflows)
                .HasForeignKey(d => d.CRMCaseTypeId)
                .HasConstraintName("FK_CRMCaseWorkflow_CRMCaseType");

            entity.HasOne(d => d.CRMCaseWorkFlowAction).WithMany(p => p.CRMCaseWorkflows)
                .HasForeignKey(d => d.CRMCaseWorkFlowActionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseWorkflow_CRMCaseWorkflowAction1");

            entity.HasOne(d => d.CRMRequestType).WithMany(p => p.CRMCaseWorkflows)
                .HasForeignKey(d => d.CRMRequestTypeId)
                .HasConstraintName("FK_CRMCaseWorkflow_CRMCaseRequestType");

            entity.HasOne(d => d.FromStatus).WithMany(p => p.CRMCaseWorkflowFromStatuses)
                .HasForeignKey(d => d.FromStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseWorkflow_CRMCaseStatus");

            entity.HasOne(d => d.ToStatus).WithMany(p => p.CRMCaseWorkflowToStatuses)
                .HasForeignKey(d => d.ToStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseWorkflow_CRMCaseStatus1");

            entity.HasOne(d => d.Workflow).WithMany(p => p.CRMCaseWorkflows)
                .HasForeignKey(d => d.WorkflowId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CRMCaseWorkflow_Workflow");
        });

        modelBuilder.Entity<CRMCaseWorkflowAction>(entity =>
        {
            entity.ToTable("CRMCaseWorkflowAction", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(120);
        });

        modelBuilder.Entity<CRMTeam>(entity =>
        {
            entity.ToTable("CRMTeam", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(50);

            entity.HasMany(d => d.People).WithMany(p => p.CRMTeams)
                .UsingEntity<Dictionary<string, object>>(
                    "CRMTeamMember",
                    r => r.HasOne<Person>().WithMany()
                        .HasForeignKey("PersonId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CRMTeamMember_Person"),
                    l => l.HasOne<CRMTeam>().WithMany()
                        .HasForeignKey("CRMTeamId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CRMTeamMember_CRMTeam"),
                    j =>
                    {
                        j.HasKey("CRMTeamId", "PersonId").HasName("PK_CRMTeamMember_1");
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

        modelBuilder.Entity<CallCycle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_CallCycle_1");

            entity.ToTable("CallCycle", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.FromDate).HasColumnType("date");
            entity.Property(e => e.ToDate).HasColumnType("date");
        });

        modelBuilder.Entity<CallCycleRoute>(entity =>
        {
            entity.ToTable("CallCycleRoute", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.RouteDate).HasColumnType("date");
        });

        modelBuilder.Entity<CashingType>(entity =>
        {
            entity.ToTable("CashingType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CommissionClass>(entity =>
        {
            entity.ToTable("CommissionClass", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.ToTable("Company", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.BBBEEAffidavit).HasDefaultValueSql("((0))");
            entity.Property(e => e.BBBEEAffidavitLevel).HasDefaultValueSql("((0))");
            entity.Property(e => e.BBBEECertificate).HasDefaultValueSql("((0))");
            entity.Property(e => e.BBBEECertificateLevel).HasDefaultValueSql("((0))");
            entity.Property(e => e.CKRegNo).HasMaxLength(100);
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.CompanyName).HasMaxLength(150);
            entity.Property(e => e.CompanyStatusId).HasDefaultValueSql("((1))");
            entity.Property(e => e.ContextId).HasDefaultValueSql("((0))");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.HeadOfficeCompId).HasMaxLength(50);
            entity.Property(e => e.IsExported).HasDefaultValueSql("((0))");
            entity.Property(e => e.LibraryDir).HasMaxLength(150);
            entity.Property(e => e.MerchantId)
                .HasMaxLength(20)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.RefCompanyId)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.SequenceNumber).HasMaxLength(10);
            entity.Property(e => e.TaxName)
                .HasMaxLength(100)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.TradingAs)
                .HasMaxLength(150)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.VatRegNumber)
                .HasMaxLength(100)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.mig_bus_cat).HasMaxLength(50);
            entity.Property(e => e.mig_keyacc_mngr).HasMaxLength(50);
            entity.Property(e => e.mig_prim_user_id)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.mig_retailer_id).HasMaxLength(50);
            entity.Property(e => e.mig_sales_person).HasMaxLength(50);
            entity.Property(e => e.mig_sales_sup).HasMaxLength(50);
            entity.Property(e => e.mig_svc_tech_id).HasMaxLength(50);

            entity.HasOne(d => d.BillToParentCompany).WithMany(p => p.InverseBillToParentCompany)
                .HasForeignKey(d => d.BillToParentCompanyId)
                .HasConstraintName("FK_Company_Company1");

            entity.HasOne(d => d.BusinessCategory).WithMany(p => p.Companies)
                .HasForeignKey(d => d.BusinessCategoryId)
                .HasConstraintName("FK_Company_BusinessCategory");

            entity.HasOne(d => d.CompanyStatus).WithMany(p => p.Companies)
                .HasForeignKey(d => d.CompanyStatusId)
                .HasConstraintName("FK_Company_CompanyStatus");

            entity.HasOne(d => d.CompanyType).WithMany(p => p.Companies)
                .HasForeignKey(d => d.CompanyTypeId)
                .HasConstraintName("FK_Company_CompanyType");

            entity.HasOne(d => d.GroupOption).WithMany(p => p.Companies)
                .HasForeignKey(d => d.GroupOptionId)
                .HasConstraintName("FK_Company_GroupOption");

            entity.HasOne(d => d.KeyAccountOption).WithMany(p => p.Companies)
                .HasForeignKey(d => d.KeyAccountOptionId)
                .HasConstraintName("FK_Company_KeyAccountOption");

            entity.HasOne(d => d.ParentCompany).WithMany(p => p.InverseParentCompany)
                .HasForeignKey(d => d.ParentCompanyId)
                .HasConstraintName("FK_Company_Company");

            entity.HasOne(d => d.Region).WithMany(p => p.Companies)
                .HasForeignKey(d => d.RegionId)
                .HasConstraintName("FK_Company_Region");

            entity.HasOne(d => d.Route).WithMany(p => p.Companies)
                .HasForeignKey(d => d.RouteId)
                .HasConstraintName("FK_Company_Route");

            entity.HasOne(d => d.VATType).WithMany(p => p.Companies)
                .HasForeignKey(d => d.VATTypeId)
                .HasConstraintName("FK_Company_VATType");

            entity.HasOne(d => d.WHTClass).WithMany(p => p.Companies)
                .HasForeignKey(d => d.WHTClassId)
                .HasConstraintName("FK_Company_WHTClass");

            entity.HasMany(d => d.CompanyPersons).WithMany(p => p.Companies)
                .UsingEntity<Dictionary<string, object>>(
                    "CompanyPerson",
                    r => r.HasOne<Person>().WithMany()
                        .HasForeignKey("PersonId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CompanyPerson_Person"),
                    l => l.HasOne<Company>().WithMany()
                        .HasForeignKey("CompanyId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CompanyPerson_Company"),
                    j =>
                    {
                        j.HasKey("CompanyId", "PersonId").HasName("PK_CompanyPerson_1");
                        j.ToTable("CompanyPerson", "crm");
                    });
        });

        modelBuilder.Entity<CompanyApprovalEntity>(entity =>
        {
            entity.ToTable("CompanyApprovalEntity", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CompanyApprovalEvidence>(entity =>
        {
            entity.ToTable("CompanyApprovalEvidence", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.ActionRequestUrl).HasMaxLength(250);
            entity.Property(e => e.CompanyApprovalEntityCode).HasMaxLength(20);
            entity.Property(e => e.CompanyVersionId).HasDefaultValueSql("((1))");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.EntityReferenceId).HasMaxLength(100);
            entity.Property(e => e.EntityVersionId).HasDefaultValueSql("((1))");
            entity.Property(e => e.Note).HasMaxLength(250);

            entity.HasOne(d => d.ApprovalEvidenceStatus).WithMany(p => p.CompanyApprovalEvidences)
                .HasForeignKey(d => d.ApprovalEvidenceStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyApprovalEvidence_ApprovalEvidenceStatus1");

            entity.HasOne(d => d.CompanyApprovalHeader).WithMany(p => p.CompanyApprovalEvidences)
                .HasForeignKey(d => d.CompanyApprovalHeaderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyApprovalEvidence_CompanyApprovalHeader");

            entity.HasOne(d => d.Person).WithMany(p => p.CompanyApprovalEvidences)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyApprovalEvidence_Person");
        });

        modelBuilder.Entity<CompanyApprovalEvidenceStatusChange>(entity =>
        {
            entity.ToTable("CompanyApprovalEvidenceStatusChange", "crm");

            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Note).HasMaxLength(250);

            entity.HasOne(d => d.ApprovalEvidenceStatus).WithMany(p => p.CompanyApprovalEvidenceStatusChanges)
                .HasForeignKey(d => d.ApprovalEvidenceStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyApprovalEvidenceStatusChange_ApprovalEvidenceStatus");

            entity.HasOne(d => d.CompanyApprovalEvidence).WithMany(p => p.CompanyApprovalEvidenceStatusChanges)
                .HasForeignKey(d => d.CompanyApprovalEvidenceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyApprovalEvidenceStatusChange_CompanyApprovalEvidence");
        });

        modelBuilder.Entity<CompanyApprovalHeader>(entity =>
        {
            entity.HasKey(e => e.CompanyApprovalHeaderId).HasName("PK_CompanyApprovalHeader_1");

            entity.ToTable("CompanyApprovalHeader", "crm");

            entity.Property(e => e.CompanyApprovalHeaderId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Approval).WithMany(p => p.CompanyApprovalHeaders)
                .HasForeignKey(d => d.ApprovalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyApprovalHeader_Approval");

            entity.HasOne(d => d.Company).WithMany(p => p.CompanyApprovalHeaders)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyApprovalHeader_Company");
        });

        modelBuilder.Entity<CompanyAudit>(entity =>
        {
            entity.HasKey(e => e.HistoryId);

            entity.ToTable("CompanyAudit", "history");

            entity.Property(e => e.HistoryId).ValueGeneratedNever();
            entity.Property(e => e.CKRegNo).HasMaxLength(100);
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.CompanyName).HasMaxLength(150);
            entity.Property(e => e.HeadOfficeCompId).HasMaxLength(50);
            entity.Property(e => e.LibraryDir).HasMaxLength(150);
            entity.Property(e => e.MerchantId).HasMaxLength(20);
            entity.Property(e => e.RefCompanyId).HasMaxLength(50);
            entity.Property(e => e.SequenceNumber).HasMaxLength(10);
            entity.Property(e => e.TaxName).HasMaxLength(100);
            entity.Property(e => e.TradingAs).HasMaxLength(150);
            entity.Property(e => e.VatRegNumber).HasMaxLength(100);
            entity.Property(e => e.mig_bus_cat).HasMaxLength(50);
            entity.Property(e => e.mig_keyacc_mngr).HasMaxLength(50);
            entity.Property(e => e.mig_prim_user_id)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.mig_retailer_id).HasMaxLength(50);
            entity.Property(e => e.mig_sales_person).HasMaxLength(50);
            entity.Property(e => e.mig_sales_sup).HasMaxLength(50);
            entity.Property(e => e.mig_svc_tech_id).HasMaxLength(50);
        });

        modelBuilder.Entity<CompanyBankDetail>(entity =>
        {
            entity.ToTable("CompanyBankDetail", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.AccountNo).HasMaxLength(100);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.BankAccountType).WithMany(p => p.CompanyBankDetails)
                .HasForeignKey(d => d.BankAccountTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyBankDetail_BankAccountType");

            entity.HasOne(d => d.BankBranch).WithMany(p => p.CompanyBankDetails)
                .HasForeignKey(d => d.BankBranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyBankDetail_BankBranch");

            entity.HasOne(d => d.Bank).WithMany(p => p.CompanyBankDetails)
                .HasForeignKey(d => d.BankId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyBankDetail_Bank");

            entity.HasOne(d => d.Company).WithMany(p => p.CompanyBankDetails)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyBankDetail_Company");
        });

        modelBuilder.Entity<CompanyBankDetailAudit>(entity =>
        {
            entity.HasKey(e => e.HistoryId);

            entity.ToTable("CompanyBankDetailAudit", "history");

            entity.Property(e => e.HistoryId).ValueGeneratedNever();
            entity.Property(e => e.AccountNo).HasMaxLength(100);
        });

        modelBuilder.Entity<CompanyBusinessHour>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_BusinessHours");

            entity.ToTable("CompanyBusinessHours", "crm");

            entity.Property(e => e.Created).HasColumnType("datetime");
            entity.Property(e => e.Modified).HasColumnType("datetime");

            entity.HasOne(d => d.BusinessDay).WithMany(p => p.CompanyBusinessHours)
                .HasForeignKey(d => d.BusinessDayId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyBusinessHours_BusinessDay");

            entity.HasOne(d => d.Company).WithMany(p => p.CompanyBusinessHours)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyBusinessHours_Company");
        });

        modelBuilder.Entity<CompanyBusinessHoursAudit>(entity =>
        {
            entity.HasKey(e => e.HistoryId);
            entity.ToTable("CompanyBusinessHoursAudit", "history");

            entity.Property(e => e.HistoryId).ValueGeneratedNever();
        });

        modelBuilder.Entity<CompanyDeltaSynch>(entity =>
        {
            entity.ToTable("CompanyDeltaSynch", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.SynchDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<CompanyDocument>(entity =>
        {
            entity.HasKey(e => new { e.CompanyId, e.DocumentId });

            entity.ToTable("CompanyDocument", "crm");

            entity.HasOne(d => d.Company).WithMany(p => p.CompanyDocuments)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyDocument_Company");

            entity.HasOne(d => d.Document).WithMany(p => p.CompanyDocuments)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyDocument_Document");
        });

        modelBuilder.Entity<CompanyDocumentAudit>(entity =>
        {
            entity.HasKey(e => e.HistoryId);

            entity.ToTable("CompanyDocumentAudit", "history");

            entity.Property(e => e.HistoryId).ValueGeneratedNever();
        });

        modelBuilder.Entity<CompanyStatus>(entity =>
        {
            entity.ToTable("CompanyStatus", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CompanyStatusChange>(entity =>
        {
            entity.ToTable("CompanyStatusChange", "crm");

            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Company).WithMany(p => p.CompanyStatusChanges)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyStatusChange_Company");

            entity.HasOne(d => d.CompanyStatus).WithMany(p => p.CompanyStatusChanges)
                .HasForeignKey(d => d.CompanyStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyStatusChange_CompanyStatus");
        });

        modelBuilder.Entity<CompanyType>(entity =>
        {
            entity.ToTable("CompanyType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<CompanyWorkflow>(entity =>
        {
            entity.ToTable("CompanyWorkflow", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description)
                .HasMaxLength(150)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.ExtendedActionTypeHandler)
                .HasMaxLength(150)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.ProcessTypeCode).HasMaxLength(50);

            entity.HasOne(d => d.CompanyWorkflowAction).WithMany(p => p.CompanyWorkflows)
                .HasForeignKey(d => d.CompanyWorkflowActionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyWorkflow_CompanyWorkflowAction");

            entity.HasOne(d => d.FromStatus).WithMany(p => p.CompanyWorkflowFromStatuses)
                .HasForeignKey(d => d.FromStatusId)
                .HasConstraintName("FK_CompanyWorkflow_CompanyStatus");

            entity.HasOne(d => d.ToStatus).WithMany(p => p.CompanyWorkflowToStatuses)
                .HasForeignKey(d => d.ToStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyWorkflow_CompanyStatus1");

            entity.HasOne(d => d.Workflow).WithMany(p => p.CompanyWorkflows)
                .HasForeignKey(d => d.WorkflowId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyWorkflow_Workflow");
        });

        modelBuilder.Entity<CompanyWorkflowAction>(entity =>
        {
            entity.ToTable("CompanyWorkflowAction", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<ContactDetail>(entity =>
        {
            entity.ToTable("ContactDetail", "crm");

            entity.HasIndex(e => e.ContactDetailTypeId, "IX_ContactDetail_ContactDetailTypeId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.ContactValue).HasMaxLength(150);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Company).WithMany(p => p.ContactDetails)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_ContactDetail_Company");

            entity.HasOne(d => d.ContactDetailType).WithMany(p => p.ContactDetails)
                .HasForeignKey(d => d.ContactDetailTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ContactDetail_ContactDetailType");

            entity.HasOne(d => d.ContactType).WithMany(p => p.ContactDetails)
                .HasForeignKey(d => d.ContactTypeId)
                .HasConstraintName("FK_ContactDetail_ContactType");

            entity.HasOne(d => d.Person).WithMany(p => p.ContactDetails)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_ContactDetail_Person");
        });

        modelBuilder.Entity<ContactDetailAudit>(entity =>
        {
            entity.HasKey(e => e.HistoryId);

            entity.ToTable("ContactDetailAudit", "history");

            entity.Property(e => e.HistoryId).ValueGeneratedNever();
            entity.Property(e => e.ContactValue).HasMaxLength(150);
        });

        modelBuilder.Entity<ContactDetailType>(entity =>
        {
            entity.ToTable("ContactDetailType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<ContactType>(entity =>
        {
            entity.ToTable("ContactType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Context)
                .HasMaxLength(10)
                .IsFixedLength();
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
            entity.HasKey(e => e.CompanyId).HasName("PK_Courier_1");

            entity.ToTable("Courier", "wms");

            entity.Property(e => e.CompanyId).ValueGeneratedNever();

            entity.HasOne(d => d.Company).WithOne(p => p.Courier)
                .HasForeignKey<Courier>(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Courier_Company");
        });

        modelBuilder.Entity<CourierDriver>(entity =>
        {
            entity.HasKey(e => new { e.CourierId, e.PersonId, e.WarehouseId });

            entity.ToTable("CourierDriver", "wms");

            entity.HasIndex(e => e.CourierId, "IX_CourierDriver_CourierId");

            entity.Property(e => e.CellNumber).HasMaxLength(50);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IdCardScan)
                .HasMaxLength(250)
                .HasDefaultValueSql("('')");

            entity.HasOne(d => d.Courier).WithMany(p => p.CourierDrivers)
                .HasForeignKey(d => d.CourierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourierDriver_Company");

            entity.HasOne(d => d.Person).WithMany(p => p.CourierDrivers)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourierDriver_Person");

            entity.HasOne(d => d.Warehouse).WithMany(p => p.CourierDrivers)
                .HasForeignKey(d => d.WarehouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourierDriver_Warehouse");
        });

        modelBuilder.Entity<Currency>(entity =>
        {
            entity.ToTable("Currency", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<DailyStartEndTime>(entity =>
        {
            entity.ToTable("DailyStartEndTime", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CurrentDate).HasColumnType("date");
            entity.Property(e => e.VehicleRegNo).HasMaxLength(30);

            entity.HasOne(d => d.CRMTeam).WithMany(p => p.DailyStartEndTimes)
                .HasForeignKey(d => d.CRMTeamId)
                .HasConstraintName("FK_DailyStartEndTime_CRMTeam");

            entity.HasOne(d => d.Person).WithMany(p => p.DailyStartEndTimes)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DailyStartEndTime_Person");

            entity.HasOne(d => d.Region).WithMany(p => p.DailyStartEndTimes)
                .HasForeignKey(d => d.RegionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DailyStartEndTime_Region");
        });

        modelBuilder.Entity<Designation>(entity =>
        {
            entity.ToTable("Designation", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Device>(entity =>
        {
            entity.ToTable("Device", "mob");

            entity.HasIndex(e => e.DeviceStatusId, "IX_Device_DeviceStatusId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Brand)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.BuildId)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.DeviceId)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.DeviceName)
                .HasMaxLength(100)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.DeviceType)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.IMEI_1)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.IMEI_2)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.Manufacturer)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.ModelName)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.OSName)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.OSVersion)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.SerialNo)
                .HasMaxLength(150)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.StatusDescription)
                .HasMaxLength(100)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.YearClass)
                .HasMaxLength(10)
                .HasDefaultValueSql("('')");

            entity.HasOne(d => d.DeviceStatus).WithMany(p => p.Devices)
                .HasForeignKey(d => d.DeviceStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Device_DeviceStatus");

            entity.HasOne(d => d.Person).WithMany(p => p.Devices)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Device_Person");
        });

        modelBuilder.Entity<DeviceStatus>(entity =>
        {
            entity.ToTable("DeviceStatus", "mob");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<District>(entity =>
        {
            entity.ToTable("District", "crm");

            entity.Property(e => e.Area).HasDefaultValueSql("((0.00))");
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Density).HasDefaultValueSql("((0.00))");
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.MIIFClass).HasMaxLength(50);
            entity.Property(e => e.Population).HasDefaultValueSql("((0.00))");
            entity.Property(e => e.Seat).HasMaxLength(100);
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.ToTable("Document", "doc");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Comment).HasMaxLength(250);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.DocumentReference).HasMaxLength(100);
            entity.Property(e => e.EncryptionSalt).HasDefaultValueSql("(newid())");
            entity.Property(e => e.FileName).HasMaxLength(100);
            entity.Property(e => e.HashSignature).HasMaxLength(150);
            entity.Property(e => e.MimeType).HasMaxLength(50);
            entity.Property(e => e.SourcedFrom)
                .HasMaxLength(150)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.StorageDirectory).HasDefaultValueSql("('')");

            entity.HasOne(d => d.DocumentCategory).WithMany(p => p.Documents)
                .HasForeignKey(d => d.DocumentCategoryId)
                .HasConstraintName("FK_Document_DocumentCategory");

            entity.HasOne(d => d.DocumentType).WithMany(p => p.Documents)
                .HasForeignKey(d => d.DocumentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Document_DocumentType");
        });

        modelBuilder.Entity<DocumentAudit>(entity =>
        {
            entity.HasKey(e => e.HistoryId);

            entity.ToTable("DocumentAudit", "history");

            entity.Property(e => e.HistoryId).ValueGeneratedNever();
            entity.Property(e => e.Comment).HasMaxLength(250);
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.FileName).HasMaxLength(100);
            entity.Property(e => e.HashSignature).HasMaxLength(150);
            entity.Property(e => e.MimeType).HasMaxLength(50);
            entity.Property(e => e.SourcedFrom).HasMaxLength(150);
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

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<EmailLog>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.From).HasMaxLength(120);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.Subject).HasMaxLength(150);
        });

        modelBuilder.Entity<EventType>(entity =>
        {
            entity.ToTable("EventType", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<ExportHistory>(entity =>
        {
            entity.ToTable("ExportHistory", "crm");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Created).HasColumnType("datetime");
            entity.Property(e => e.Modified).HasColumnType("datetime");
        });

        modelBuilder.Entity<FinancialClass>(entity =>
        {
            entity.ToTable("FinancialClass", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<FleetType>(entity =>
        {
            entity.ToTable("FleetType", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(120);
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<FuelType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_FuelType_1");

            entity.ToTable("FuelType", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(120);
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<Gender>(entity =>
        {
            entity.ToTable("Gender", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<GroupOption>(entity =>
        {
            entity.ToTable("GroupOption");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(50);
            entity.Property(e => e.Modified).HasColumnType("datetime");
        });

        modelBuilder.Entity<ITCRiskType>(entity =>
        {
            entity.ToTable("ITCRiskType", "crm");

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
            entity.Property(e => e.Extended1).HasMaxLength(200);
            entity.Property(e => e.Extended2).HasMaxLength(200);
            entity.Property(e => e.Extended3).HasMaxLength(200);
            entity.Property(e => e.InvoiceAmount).HasDefaultValueSql("((0.00))");
            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.MinStockLevel).HasDefaultValueSql("((1))");
            entity.Property(e => e.Notes)
                .HasMaxLength(250)
                .IsFixedLength();
            entity.Property(e => e.PONumber).HasMaxLength(50);
            entity.Property(e => e.QtyOnHand).HasDefaultValueSql("((1))");
            entity.Property(e => e.ReOrderLevel).HasDefaultValueSql("((1))");
            entity.Property(e => e.SerialNumber).HasMaxLength(150);
            entity.Property(e => e.UnitPrice).HasDefaultValueSql("((0.00))");

            entity.HasOne(d => d.InventoryStatus).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.InventoryStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inventory_InventoryStatus");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK_Inventory_Inventory");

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

            entity.HasMany(d => d.ChildInventories).WithMany(p => p.ParentInventories)
                .UsingEntity<Dictionary<string, object>>(
                    "CompositeInventory",
                    r => r.HasOne<Inventory>().WithMany()
                        .HasForeignKey("ChildInventoryId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Composite__Child__35D46EA8"),
                    l => l.HasOne<Inventory>().WithMany()
                        .HasForeignKey("ParentInventoryId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Composite__Paren__34E04A6F"),
                    j =>
                    {
                        j.HasKey("ParentInventoryId", "ChildInventoryId").HasName("PK__Composit__0FAC268EAEF3ABAA");
                        j.ToTable("CompositeInventory", "wms");
                    });

            entity.HasMany(d => d.ParentInventories).WithMany(p => p.ChildInventories)
                .UsingEntity<Dictionary<string, object>>(
                    "CompositeInventory",
                    r => r.HasOne<Inventory>().WithMany()
                        .HasForeignKey("ParentInventoryId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Composite__Paren__34E04A6F"),
                    l => l.HasOne<Inventory>().WithMany()
                        .HasForeignKey("ChildInventoryId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Composite__Child__35D46EA8"),
                    j =>
                    {
                        j.HasKey("ParentInventoryId", "ChildInventoryId").HasName("PK__Composit__0FAC268EAEF3ABAA");
                        j.ToTable("CompositeInventory", "wms");
                    });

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

        modelBuilder.Entity<InventoryAudit>(entity =>
        {
            entity.HasKey(e => e.HistoryId);

            entity.ToTable("InventoryAudit", "history");

            entity.Property(e => e.HistoryId).ValueGeneratedNever();
            entity.Property(e => e.Extended1).HasMaxLength(200);
            entity.Property(e => e.Extended2).HasMaxLength(200);
            entity.Property(e => e.Extended3).HasMaxLength(200);
            entity.Property(e => e.InvoiceNumber).HasMaxLength(50);
            entity.Property(e => e.Notes)
                .HasMaxLength(250)
                .IsFixedLength();
            entity.Property(e => e.PONumber).HasMaxLength(50);
            entity.Property(e => e.SerialNumber).HasMaxLength(150);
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

        modelBuilder.Entity<InventoryWarehouseLocation>(entity =>
        {
            entity.HasKey(e => new { e.InventoryId, e.WarehouseLocationId });

            entity.ToTable("InventoryWarehouseLocation", "wms");

            entity.HasOne(d => d.Inventory).WithMany(p => p.InventoryWarehouseLocations)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryWarehouseLocation_Inventory");

            entity.HasOne(d => d.WarehouseLocation).WithMany(p => p.InventoryWarehouseLocations)
                .HasForeignKey(d => d.WarehouseLocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryWarehouseLocation_WarehouseLocation");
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
                .HasConstraintName("FK_JobCard_Person");

            entity.HasOne(d => d.CRMCase).WithMany(p => p.JobCards)
                .HasForeignKey(d => d.CRMCaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCard_CRMCase");

            entity.HasOne(d => d.CurrentStatus).WithMany(p => p.JobCards)
                .HasForeignKey(d => d.CurrentStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCard_JobCardStatus");

            entity.HasOne(d => d.JobCardResolutionType1).WithMany(p => p.JobCards)
                .HasForeignKey(d => d.JobCardResolutionType1Id)
                .HasConstraintName("FK_JobCard_JobCardResolutionType1");

            entity.HasOne(d => d.JobCardResolutionType2).WithMany(p => p.JobCards)
                .HasForeignKey(d => d.JobCardResolutionType2Id)
                .HasConstraintName("FK_JobCard_JobCardResolutionType2");

            entity.HasOne(d => d.JobCardResolutionType3).WithMany(p => p.JobCards)
                .HasForeignKey(d => d.JobCardResolutionType3Id)
                .HasConstraintName("FK_JobCard_JobCardResolutionType3");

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

        modelBuilder.Entity<JobCardActivity>(entity =>
        {
            entity.ToTable("JobCardActivity", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(150);

            entity.HasOne(d => d.JobCardType).WithMany(p => p.JobCardActivities)
                .HasForeignKey(d => d.JobCardTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardActivity_JobCardType");
        });

        modelBuilder.Entity<JobCardActivityItem>(entity =>
        {
            entity.ToTable("JobCardActivityItem", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BindTo).HasMaxLength(100);
            entity.Property(e => e.ControlTypeName).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.ValueTypeName).HasMaxLength(100);

            entity.HasOne(d => d.JobCardActivity).WithMany(p => p.JobCardActivityItems)
                .HasForeignKey(d => d.JobCardActivityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardActivityItem_JobCardActivity");

            entity.HasOne(d => d.JobCardActivitySection).WithMany(p => p.JobCardActivityItems)
                .HasForeignKey(d => d.JobCardActivitySectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardActivityItem_JobCardActivitySection");
        });

        modelBuilder.Entity<JobCardActivityItemResponse>(entity =>
        {
            entity.ToTable("JobCardActivityItemResponse", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ResponseValue).HasMaxLength(250);

            entity.HasOne(d => d.JobCardActivityItem).WithMany(p => p.JobCardActivityItemResponses)
                .HasForeignKey(d => d.JobCardActivityItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardActivityItemResponse_JobCardActivityItem");

            entity.HasOne(d => d.JobCard).WithMany(p => p.JobCardActivityItemResponses)
                .HasForeignKey(d => d.JobCardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardActivityItemResponse_JobCard");
        });

        modelBuilder.Entity<JobCardActivityItemResponseDocument>(entity =>
        {
            entity.ToTable("JobCardActivityItemResponseDocument", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Document).WithMany(p => p.JobCardActivityItemResponseDocuments)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardActivityItemResponseDocument_Document");

            entity.HasOne(d => d.JobCardActivityItemResponse).WithMany(p => p.JobCardActivityItemResponseDocuments)
                .HasForeignKey(d => d.JobCardActivityItemResponseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardActivityItemResponseDocument_JobCardActivityItemResponse");
        });

        modelBuilder.Entity<JobCardActivityResponse>(entity =>
        {
            entity.HasKey(e => new { e.JobCardId, e.JobCardActivityId });

            entity.ToTable("JobCardActivityResponse", "crm");

            entity.HasOne(d => d.JobCardActivity).WithMany(p => p.JobCardActivityResponses)
                .HasForeignKey(d => d.JobCardActivityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardActivityResponse_JobCardActivity");

            entity.HasOne(d => d.JobCard).WithMany(p => p.JobCardActivityResponses)
                .HasForeignKey(d => d.JobCardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardActivityResponse_JobCard");
        });

        modelBuilder.Entity<JobCardActivitySection>(entity =>
        {
            entity.ToTable("JobCardActivitySection", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(120);
        });

        modelBuilder.Entity<JobCardActivityStatus>(entity =>
        {
            entity.ToTable("JobCardActivityStatus", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<JobCardActivityWorkflow>(entity =>
        {
            entity.ToTable("JobCardActivityWorkflow", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.ExtendedActionTypeHandler).HasMaxLength(150);
            entity.Property(e => e.ProcessTypeCode).HasMaxLength(20);
            entity.Property(e => e.TypicalRoleType).HasMaxLength(50);

            entity.HasOne(d => d.JobCardActivityWorkFlowAction).WithMany(p => p.JobCardActivityWorkflows)
                .HasForeignKey(d => d.JobCardActivityWorkFlowActionId)
                .HasConstraintName("FK_JobCardActivityWorkflow_JobCardActivityWorkflowAction");

            entity.HasOne(d => d.JobCardType).WithMany(p => p.JobCardActivityWorkflows)
                .HasForeignKey(d => d.JobCardTypeId)
                .HasConstraintName("FK_JobCardActivityWorkflow_JobCardType");

            entity.HasOne(d => d.Workflow).WithMany(p => p.JobCardActivityWorkflows)
                .HasForeignKey(d => d.WorkflowId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardActivityWorkflow_Workflow");
        });

        modelBuilder.Entity<JobCardActivityWorkflowAction>(entity =>
        {
            entity.ToTable("JobCardActivityWorkflowAction", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<JobCardApproval>(entity =>
        {
            entity.HasKey(e => new { e.ApprovalHeaderId, e.ApprovalEvidenceId, e.JobCardId });

            entity.ToTable("JobCardApproval", "wms");

            entity.HasIndex(e => e.ApprovalEvidenceId, "IX_JobCardApproval_ApprovalEvidenceId");

            entity.HasIndex(e => e.JobCardId, "IX_JobCardApproval_JobCardId");

            entity.Property(e => e.JobCardId).HasDefaultValueSql("(newsequentialid())");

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
        });

        modelBuilder.Entity<JobCardAudit>(entity =>
        {
            entity.HasKey(e => e.HistoryId);

            entity.ToTable("JobCardAudit", "history");

            entity.Property(e => e.HistoryId).ValueGeneratedNever();
        });

        modelBuilder.Entity<JobCardCaseDetail>(entity =>
        {
            entity.HasKey(e => e.JobCardId);

            entity.ToTable("JobCardCaseDetail", "crm");

            entity.Property(e => e.JobCardId).ValueGeneratedNever();
            entity.Property(e => e.AddressCity).HasMaxLength(100);
            entity.Property(e => e.AddressLine1).HasMaxLength(200);
            entity.Property(e => e.AddressLine2).HasMaxLength(100);
            entity.Property(e => e.AddressLine3).HasMaxLength(100);
            entity.Property(e => e.AddressLine4)
                .HasMaxLength(100)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.AddressPostalCode)
                .HasMaxLength(20)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.CompanyName).HasMaxLength(150);
            entity.Property(e => e.ContactName).HasMaxLength(150);
            entity.Property(e => e.ContactNumber).HasMaxLength(100);
            entity.Property(e => e.CustReferenceNo).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.GPSCoOrdinates)
                .HasMaxLength(100)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.ProblemShortDescription)
                .HasMaxLength(150)
                .IsFixedLength();
            entity.Property(e => e.ReferenceNo).HasMaxLength(50);
            entity.Property(e => e.RetailerId).HasMaxLength(50);
            entity.Property(e => e.RouteNumber).HasMaxLength(10);
            entity.Property(e => e.SalesRegionName).HasMaxLength(100);
            entity.Property(e => e.TeamName).HasMaxLength(100);

            entity.HasOne(d => d.JobCard).WithOne(p => p.JobCardCaseDetail)
                .HasForeignKey<JobCardCaseDetail>(d => d.JobCardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardCaseDetail_JobCard");
        });

        modelBuilder.Entity<JobCardDocument>(entity =>
        {
            entity.HasKey(e => new { e.JobCardId, e.DocumentId });

            entity.ToTable("JobCardDocument", "crm");

            entity.HasOne(d => d.Document).WithMany(p => p.JobCardDocuments)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardDocument_Document");

            entity.HasOne(d => d.JobCardActivityItem).WithMany(p => p.JobCardDocuments)
                .HasForeignKey(d => d.JobCardActivityItemId)
                .HasConstraintName("FK_JobCardDocument_JobCardActivityItem");

            entity.HasOne(d => d.JobCard).WithMany(p => p.JobCardDocuments)
                .HasForeignKey(d => d.JobCardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardDocument_JobCard");
        });

        modelBuilder.Entity<JobCardOperatingTime>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_JobCardOperatingTime_1");

            entity.ToTable("JobCardOperatingTime", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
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

        modelBuilder.Entity<JobCardResolutionType1>(entity =>
        {
            entity.ToTable("JobCardResolutionType1", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.ResolutionType).HasMaxLength(100);
        });

        modelBuilder.Entity<JobCardResolutionType2>(entity =>
        {
            entity.ToTable("JobCardResolutionType2", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.ResolutionType).HasMaxLength(100);
        });

        modelBuilder.Entity<JobCardResolutionType3>(entity =>
        {
            entity.ToTable("JobCardResolutionType3", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.ResolutionType).HasMaxLength(100);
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
            entity.HasKey(e => e.Id).HasName("PK_JobCardStatusChange_1");

            entity.ToTable("JobCardStatusChange", "crm");

            entity.HasIndex(e => e.JobCardId, "IX_JobCardStatusChange_JobCardId");

            entity.HasIndex(e => e.JobCardStatusId, "IX_JobCardStatusChange_JobCardStatusId");

            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.GPSCoOrdinates).HasMaxLength(100);

            entity.HasOne(d => d.AssignedTo).WithMany(p => p.JobCardStatusChanges)
                .HasForeignKey(d => d.AssignedToId)
                .HasConstraintName("FK_JobCardStatusChange_Person");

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

        modelBuilder.Entity<JobCardWorkflow>(entity =>
        {
            entity.ToTable("JobCardWorkflow", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CanEdit)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.ExtendedActionTypeHandler).HasMaxLength(150);
            entity.Property(e => e.ProcessTypeCode).HasMaxLength(20);
            entity.Property(e => e.TypicalRoleType).HasMaxLength(50);
            entity.Property(e => e.WriteTransaction).HasDefaultValueSql("((0))");

            entity.HasOne(d => d.FromStatus).WithMany(p => p.JobCardWorkflowFromStatuses)
                .HasForeignKey(d => d.FromStatusId)
                .HasConstraintName("FK_JobCardWorkflow_JobCardStatus1");

            entity.HasOne(d => d.JobCardType).WithMany(p => p.JobCardWorkflows)
                .HasForeignKey(d => d.JobCardTypeId)
                .HasConstraintName("FK_JobCardWorkflow_JobCardType");

            entity.HasOne(d => d.JobCardWorkflowAction).WithMany(p => p.JobCardWorkflows)
                .HasForeignKey(d => d.JobCardWorkflowActionId)
                .HasConstraintName("FK_JobCardWorkflow_JobCardWorkflowAction");

            entity.HasOne(d => d.ToStatus).WithMany(p => p.JobCardWorkflowToStatuses)
                .HasForeignKey(d => d.ToStatusId)
                .HasConstraintName("FK_JobCardWorkflow_JobCardStatus");

            entity.HasOne(d => d.Workflow).WithMany(p => p.JobCardWorkflows)
                .HasForeignKey(d => d.WorkflowId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobCardWorkflow_Workflow");
        });

        modelBuilder.Entity<JobCardWorkflowAction>(entity =>
        {
            entity.ToTable("JobCardWorkflowAction", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<KeyAccountOption>(entity =>
        {
            entity.ToTable("KeyAccountOption");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(50);
            entity.Property(e => e.Modied).HasColumnType("datetime");
        });

        modelBuilder.Entity<Language>(entity =>
        {
            entity.ToTable("Language", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<LicenceStatus>(entity =>
        {
            entity.ToTable("LicenceStatus", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<LicenceType>(entity =>
        {
            entity.ToTable("LicenceType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.ToTable("Manufacturer", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<OnlineType>(entity =>
        {
            entity.ToTable("OnlineType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Order", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.TellerId).HasMaxLength(20);
            entity.Property(e => e.TerminalId).HasMaxLength(20);

            entity.HasOne(d => d.OrderStatus).WithMany(p => p.Orders)
                .HasForeignKey(d => d.OrderStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_OrderStatus");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItem", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItem_Order");

            entity.HasOne(d => d.Product).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItem_Product");
        });

        modelBuilder.Entity<OrderStatus>(entity =>
        {
            entity.ToTable("OrderStatus", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.Name).HasMaxLength(20);
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.ToTable("PaymentMethod", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.ToTable("Person", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.ContactNumber).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.DOB).HasColumnType("datetime");
            entity.Property(e => e.Department).HasMaxLength(50);
            entity.Property(e => e.EmailAddress).HasMaxLength(150);
            entity.Property(e => e.EmployeeNumber).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.IDNumber).HasMaxLength(50);
            entity.Property(e => e.LicenceCode).HasMaxLength(50);
            entity.Property(e => e.LicenceNo).HasMaxLength(50);
            entity.Property(e => e.OtherName).HasMaxLength(100);
            entity.Property(e => e.PassportExpiryDate).HasColumnType("date");
            entity.Property(e => e.PassportNumber).HasMaxLength(50);
            entity.Property(e => e.PermitConditions).HasMaxLength(150);
            entity.Property(e => e.PermitDateIssued).HasColumnType("datetime");
            entity.Property(e => e.PermitExpiryDate).HasColumnType("date");
            entity.Property(e => e.PermitType).HasMaxLength(150);
            entity.Property(e => e.Surname).HasMaxLength(100);
            entity.Property(e => e.mig_pers_type)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");

            entity.HasOne(d => d.Designation).WithMany(p => p.People)
                .HasForeignKey(d => d.DesignationId)
                .HasConstraintName("FK_Person_Designation");

            entity.HasOne(d => d.Gender).WithMany(p => p.People)
                .HasForeignKey(d => d.GenderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Person_Gender");

            entity.HasOne(d => d.Title).WithMany(p => p.People)
                .HasForeignKey(d => d.TitleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Person_Title");

            entity.HasMany(d => d.PersonCompanyAccess).WithMany(p => p.PersonCompanyAccess)
                .UsingEntity<Dictionary<string, object>>(
                    "PersonCompanyAccess",
                    r => r.HasOne<Company>().WithMany()
                        .HasForeignKey("CompanyId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__PersonCom__Compa__4D76EE0F"),
                    l => l.HasOne<Person>().WithMany()
                        .HasForeignKey("PersonId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__PersonCom__Perso__4C82C9D6"),
                    j =>
                    {
                        j.HasKey("PersonId", "CompanyId").HasName("PK__PersonCo__78F68A2FEA3FF654");
                        j.ToTable("PersonCompanyAccess", "crm");
                    });

            entity.HasMany(d => d.PersonWarehouseAccess).WithMany(p => p.PersonWarehouseAccess)
                .UsingEntity<Dictionary<string, object>>(
                    "PersonWarehouseAccess",
                    r => r.HasOne<Warehouse>().WithMany()
                        .HasForeignKey("WarehouseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__PersonWar__Wareh__55180FD7"),
                    l => l.HasOne<Person>().WithMany()
                        .HasForeignKey("PersonId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__PersonWar__Perso__5423EB9E"),
                    j =>
                    {
                        j.HasKey("PersonId", "WarehouseId").HasName("PK__PersonWa__284F711ADFAC440D");
                        j.ToTable("PersonWarehouseAccess", "wms");
                    });
        });

        modelBuilder.Entity<PersonAudit>(entity =>
        {
            entity.HasKey(e => e.HistoryId);

            entity.ToTable("PersonAudit", "history");

            entity.Property(e => e.HistoryId).ValueGeneratedNever();
            entity.Property(e => e.ContactNumber).HasMaxLength(20);
            entity.Property(e => e.DOB).HasColumnType("datetime");
            entity.Property(e => e.Department).HasMaxLength(50);
            entity.Property(e => e.EmailAddress).HasMaxLength(150);
            entity.Property(e => e.EmployeeNumber).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.IDNumber).HasMaxLength(50);
            entity.Property(e => e.LicenceCode).HasMaxLength(50);
            entity.Property(e => e.LicenceNo).HasMaxLength(50);
            entity.Property(e => e.OtherName).HasMaxLength(100);
            entity.Property(e => e.PassportExpiryDate).HasColumnType("date");
            entity.Property(e => e.PassportNumber).HasMaxLength(50);
            entity.Property(e => e.PermitConditions).HasMaxLength(150);
            entity.Property(e => e.PermitDateIssued).HasColumnType("datetime");
            entity.Property(e => e.PermitExpiryDate).HasColumnType("date");
            entity.Property(e => e.PermitType).HasMaxLength(150);
            entity.Property(e => e.Surname).HasMaxLength(100);
            entity.Property(e => e.mig_pers_type).HasMaxLength(50);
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
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.ExternalCode).HasMaxLength(40);
            entity.Property(e => e.UnitPrice).HasDefaultValueSql("((0.00))");

            entity.HasOne(d => d.Currency).WithMany(p => p.Products)
                .HasForeignKey(d => d.CurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Product_Currency");

            entity.HasOne(d => d.Manufacturer).WithMany(p => p.Products)
                .HasForeignKey(d => d.ManufacturerId)
                .HasConstraintName("FK_Product_Manufacturer");

            entity.HasOne(d => d.ParentProduct).WithMany(p => p.InverseParentProduct)
                .HasForeignKey(d => d.ParentProductId)
                .HasConstraintName("FK_Product_Product");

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

            entity.HasOne(d => d.ProductType).WithMany(p => p.Products)
                .HasForeignKey(d => d.ProductTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Product_ProductType");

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

            entity.HasMany(d => d.ChildProducts).WithMany(p => p.ParentProducts)
                .UsingEntity<Dictionary<string, object>>(
                    "CompositeProduct",
                    r => r.HasOne<Product>().WithMany()
                        .HasForeignKey("ChildProductId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Composite__Child__39A4FF8C"),
                    l => l.HasOne<Product>().WithMany()
                        .HasForeignKey("ParentProductId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Composite__Paren__38B0DB53"),
                    j =>
                    {
                        j.HasKey("ParentProductId", "ChildProductId").HasName("PK__Composit__8803D4BA8635AA83");
                        j.ToTable("CompositeProduct", "wms");
                    });

            entity.HasMany(d => d.ParentProducts).WithMany(p => p.ChildProducts)
                .UsingEntity<Dictionary<string, object>>(
                    "CompositeProduct",
                    r => r.HasOne<Product>().WithMany()
                        .HasForeignKey("ParentProductId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Composite__Paren__38B0DB53"),
                    l => l.HasOne<Product>().WithMany()
                        .HasForeignKey("ChildProductId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Composite__Child__39A4FF8C"),
                    j =>
                    {
                        j.HasKey("ParentProductId", "ChildProductId").HasName("PK__Composit__8803D4BA8635AA83");
                        j.ToTable("CompositeProduct", "wms");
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

        modelBuilder.Entity<PublicHoliday>(entity =>
        {
            entity.ToTable("PublicHoliday", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.HolidayDate).HasColumnType("date");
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
            entity.Property(e => e.IsMedia).HasDefaultValueSql("((0))");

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
            entity.Property(e => e.MagisterialDistrict).HasMaxLength(100);
            entity.Property(e => e.PostalCode).HasMaxLength(10);
            entity.Property(e => e.SubDistrict).HasMaxLength(100);

            entity.HasOne(d => d.Country).WithMany(p => p.Regions)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Region_Country");

            entity.HasOne(d => d.Province).WithMany(p => p.Regions)
                .HasForeignKey(d => d.ProvinceId)
                .HasConstraintName("FK_Region_Province");

            entity.HasMany(d => d.Suburbs).WithMany(p => p.Regions)
                .UsingEntity<Dictionary<string, object>>(
                    "RegionSuburb",
                    r => r.HasOne<Suburb>().WithMany()
                        .HasForeignKey("SuburbId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RegionSuburb_Suburb"),
                    l => l.HasOne<Region>().WithMany()
                        .HasForeignKey("RegionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RegionSuburb_Region"),
                    j =>
                    {
                        j.HasKey("RegionId", "SuburbId");
                        j.ToTable("RegionSuburb", "crm");
                    });
        });

        modelBuilder.Entity<RetailerMaster>(entity =>
        {
            entity.HasKey(e => new { e.RetailerId, e.CompanyId });

            entity.ToTable("RetailerMaster", "crm");

            entity.Property(e => e.Created).HasColumnType("date");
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
                .HasConstraintName("FK_RetailerNote_RetailerProfile");
        });

        modelBuilder.Entity<RetailerProfile>(entity =>
        {
            entity.HasKey(e => e.CompanyId);

            entity.ToTable("RetailerProfile", "crm");

            entity.Property(e => e.CompanyId).ValueGeneratedNever();
            entity.Property(e => e.APPC).HasMaxLength(10);
            entity.Property(e => e.ApprovedBy).HasMaxLength(20);
            entity.Property(e => e.BillToRetailerId).HasMaxLength(50);
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.DDRID).HasMaxLength(20);
            entity.Property(e => e.DepositAmount).HasColumnType("money");
            entity.Property(e => e.DepositPaid).HasColumnType("datetime");
            entity.Property(e => e.DepositReference).HasMaxLength(150);
            entity.Property(e => e.ESConnectId).HasMaxLength(20);
            entity.Property(e => e.ITCRiskScore).HasDefaultValueSql("((0))");
            entity.Property(e => e.ITCRiskTypeId).HasDefaultValueSql("('')");
            entity.Property(e => e.OnlinePriv).HasMaxLength(20);
            entity.Property(e => e.PrefundDeposit).HasColumnType("money");
            entity.Property(e => e.Prefunded).HasDefaultValueSql("((0))");
            entity.Property(e => e.ReportToRetailerId).HasMaxLength(50);
            entity.Property(e => e.RetailerId).HasMaxLength(50);
            entity.Property(e => e.SalesClass).HasMaxLength(20);
            entity.Property(e => e.StoreType)
                .HasMaxLength(100)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.TerminalInstructionDate).HasColumnType("datetime");
            entity.Property(e => e.WeeklySalesLimit).HasMaxLength(20);
            entity.Property(e => e.mig_b2b_alias).HasMaxLength(20);
            entity.Property(e => e.mig_store_typ).HasMaxLength(50);

            entity.HasOne(d => d.CashingType).WithMany(p => p.RetailerProfiles)
                .HasForeignKey(d => d.CashingTypeId)
                .HasConstraintName("FK_RetailerProfile_CashingType");

            entity.HasOne(d => d.Company).WithOne(p => p.RetailerProfile)
                .HasForeignKey<RetailerProfile>(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RetailerProfile_Company");

            entity.HasOne(d => d.FinancialClass).WithMany(p => p.RetailerProfiles)
                .HasForeignKey(d => d.FinancialClassId)
                .HasConstraintName("FK_RetailerProfile_FinancialClass");

            entity.HasOne(d => d.ITCRiskType).WithMany(p => p.RetailerProfiles)
                .HasForeignKey(d => d.ITCRiskTypeId)
                .HasConstraintName("FK_RetailerProfile_ITCRiskType");

            entity.HasOne(d => d.MagisterialDistrict).WithMany(p => p.RetailerProfiles)
                .HasForeignKey(d => d.MagisterialDistrictId)
                .HasConstraintName("FK_RetailerProfile_District");

            entity.HasOne(d => d.OnlineType).WithMany(p => p.RetailerProfiles)
                .HasForeignKey(d => d.OnlineTypeId)
                .HasConstraintName("FK_RetailerProfile_OnlineType");

            entity.HasOne(d => d.RetailerStatus).WithMany(p => p.RetailerProfiles)
                .HasForeignKey(d => d.RetailerStatusId)
                .HasConstraintName("FK_RetailerProfile_RetailerStatus");

            entity.HasOne(d => d.RetailerType).WithMany(p => p.RetailerProfiles)
                .HasForeignKey(d => d.RetailerTypeId)
                .HasConstraintName("FK_RetailerProfile_RetailerType");

            entity.HasOne(d => d.StoreTypeNavigation).WithMany(p => p.RetailerProfiles)
                .HasForeignKey(d => d.StoreTypeId)
                .HasConstraintName("FK_RetailerProfile_StoreType");
        });

        modelBuilder.Entity<RetailerProfileAudit>(entity =>
        {
            entity.HasKey(e => e.HistoryId);

            entity.ToTable("RetailerProfileAudit", "history");

            entity.Property(e => e.HistoryId).ValueGeneratedNever();
            entity.Property(e => e.APPC).HasMaxLength(10);
            entity.Property(e => e.ApprovedBy).HasMaxLength(20);
            entity.Property(e => e.BillToRetailerId).HasMaxLength(50);
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.DDRID).HasMaxLength(20);
            entity.Property(e => e.DepositAmount).HasColumnType("money");
            entity.Property(e => e.DepositPaid).HasColumnType("datetime");
            entity.Property(e => e.DepositReference).HasMaxLength(150);
            entity.Property(e => e.ESConnectId).HasMaxLength(20);
            entity.Property(e => e.OnlinePriv).HasMaxLength(20);
            entity.Property(e => e.PrefundDeposit).HasColumnType("money");
            entity.Property(e => e.Prefunded).HasDefaultValueSql("((0))");
            entity.Property(e => e.ReportToRetailerId).HasMaxLength(50);
            entity.Property(e => e.RetailerId).HasMaxLength(50);
            entity.Property(e => e.SalesClass).HasMaxLength(20);
            entity.Property(e => e.StoreType).HasMaxLength(100);
            entity.Property(e => e.TerminalInstructionDate).HasColumnType("datetime");
            entity.Property(e => e.WeeklySalesLimit).HasMaxLength(20);
            entity.Property(e => e.mig_b2b_alias).HasMaxLength(20);
            entity.Property(e => e.mig_store_typ).HasMaxLength(50);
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

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.DefaultLangCode)
                .HasMaxLength(20)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.FinancialClass)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.TellerNumber).HasMaxLength(50);
            entity.Property(e => e.mig_pwd).HasMaxLength(50);
            entity.Property(e => e.mig_status).HasMaxLength(50);
            entity.Property(e => e.mig_user_id).HasMaxLength(50);
            entity.Property(e => e.mig_user_name).HasMaxLength(50);

            entity.HasOne(d => d.Company).WithMany(p => p.RetailerTellers)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RetailerTeller_RetailerProfile");

            entity.HasOne(d => d.TellerSST).WithMany(p => p.RetailerTellers)
                .HasForeignKey(d => d.TellerSSTId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RetailerTeller_TellerSST");

            entity.HasOne(d => d.TellerType).WithMany(p => p.RetailerTellers)
                .HasForeignKey(d => d.TellerTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RetailerTeller_TellerType");

            entity.HasOne(d => d.Template).WithMany(p => p.RetailerTellers)
                .HasForeignKey(d => d.TemplateId)
                .HasConstraintName("FK_RetailerTeller_TemplateName");
        });

        modelBuilder.Entity<RetailerTellerAudit>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("PK_RetailerTeller");

            entity.ToTable("RetailerTellerAudit", "history");

            entity.Property(e => e.HistoryId).ValueGeneratedNever();
            entity.Property(e => e.DefaultLangCode).HasMaxLength(20);
            entity.Property(e => e.FinancialClass).HasMaxLength(50);
            entity.Property(e => e.TellerNumber).HasMaxLength(50);
            entity.Property(e => e.mig_pwd).HasMaxLength(50);
            entity.Property(e => e.mig_status).HasMaxLength(50);
            entity.Property(e => e.mig_user_id).HasMaxLength(50);
            entity.Property(e => e.mig_user_name).HasMaxLength(50);
        });

        modelBuilder.Entity<RetailerTerminal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_RetailerTerminal_1");

            entity.ToTable("RetailerTerminal", "crm");

            entity.HasIndex(e => e.RetailerTellerId, "IX_RetailerTerminal_RetailerTellerId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CommissionClassId).HasDefaultValueSql("((1))");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.TerminalNumber).HasMaxLength(50);
            entity.Property(e => e.mig_es_updated).HasMaxLength(50);
            entity.Property(e => e.mig_esconnectid).HasMaxLength(50);
            entity.Property(e => e.mig_printer_serialno).HasMaxLength(50);
            entity.Property(e => e.mig_router_serialno).HasMaxLength(50);
            entity.Property(e => e.mig_serialno).HasMaxLength(50);
            entity.Property(e => e.mig_term_deinst_date).HasMaxLength(50);
            entity.Property(e => e.mig_term_inst_date)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.mig_tktchkr_serialno).HasMaxLength(50);
            entity.Property(e => e.mig_transmtr_serialno).HasMaxLength(50);

            entity.HasOne(d => d.Company).WithMany(p => p.RetailerTerminals)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RetailerTerminal_RetailerProfile");

            entity.HasOne(d => d.Template).WithMany(p => p.RetailerTerminals)
                .HasForeignKey(d => d.TemplateId)
                .HasConstraintName("FK_RetailerTerminal_TemplateName");

            entity.HasOne(d => d.TerminalType).WithMany(p => p.RetailerTerminals)
                .HasForeignKey(d => d.TerminalTypeId)
                .HasConstraintName("FK_RetailerTerminal_TerminalType");
        });

        modelBuilder.Entity<RetailerTerminalAudit>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("PK_RetailerTerminal_1");

            entity.ToTable("RetailerTerminalAudit", "history");

            entity.Property(e => e.HistoryId).ValueGeneratedNever();
            entity.Property(e => e.TerminalNumber).HasMaxLength(50);
            entity.Property(e => e.mig_es_updated).HasMaxLength(50);
            entity.Property(e => e.mig_esconnectid).HasMaxLength(50);
            entity.Property(e => e.mig_printer_serialno).HasMaxLength(50);
            entity.Property(e => e.mig_router_serialno).HasMaxLength(50);
            entity.Property(e => e.mig_serialno).HasMaxLength(50);
            entity.Property(e => e.mig_term_deinst_date).HasMaxLength(50);
            entity.Property(e => e.mig_term_inst_date)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.mig_tktchkr_serialno).HasMaxLength(50);
            entity.Property(e => e.mig_transmtr_serialno).HasMaxLength(50);
        });

        modelBuilder.Entity<RetailerType>(entity =>
        {
            entity.ToTable("RetailerType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Route>(entity =>
        {
            entity.ToTable("Route", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<SalesArea>(entity =>
        {
            entity.ToTable("SalesArea");

            entity.Property(e => e.Code).HasMaxLength(10);
            entity.Property(e => e.Created).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.Modified).HasColumnType("datetime");
        });

        modelBuilder.Entity<SequenceNumber>(entity =>
        {
            entity.ToTable("SequenceNumber", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(100);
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

        modelBuilder.Entity<StockAudit>(entity =>
        {
            entity.ToTable("StockAudit", "wms");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.RetailerId).HasMaxLength(50);

            entity.HasOne(d => d.AssignedTo).WithMany(p => p.StockAudits)
                .HasForeignKey(d => d.AssignedToId)
                .HasConstraintName("FK_StockAudit_Person");

            entity.HasOne(d => d.CRMTeam).WithMany(p => p.StockAudits)
                .HasForeignKey(d => d.CRMTeamId)
                .HasConstraintName("FK_StockAudit_CRMTeam");

            entity.HasOne(d => d.StockAuditStatus).WithMany(p => p.StockAudits)
                .HasForeignKey(d => d.StockAuditStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockAudit_StockAuditStatus");

            entity.HasOne(d => d.StockAuditType).WithMany(p => p.StockAudits)
                .HasForeignKey(d => d.StockAuditTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockAudit_StockAuditType");

            entity.HasOne(d => d.Warehouse).WithMany(p => p.StockAudits)
                .HasForeignKey(d => d.WarehouseId)
                .HasConstraintName("FK_StockAudit_Warehouse");
        });

        modelBuilder.Entity<StockAuditItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_StockAutiItem");

            entity.ToTable("StockAuditItem", "wms");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.SerialNumber).HasMaxLength(150);

            entity.HasOne(d => d.Product).WithMany(p => p.StockAuditItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockAuditItem_Product");

            entity.HasOne(d => d.StockAudit).WithMany(p => p.StockAuditItems)
                .HasForeignKey(d => d.StockAuditId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockAutiItem_StockAudit");
        });

        modelBuilder.Entity<StockAuditStatus>(entity =>
        {
            entity.ToTable("StockAuditStatus", "wms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(20);
        });

        modelBuilder.Entity<StockAuditStatusChange>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_StockAuditStatusChange_1");

            entity.ToTable("StockAuditStatusChange", "wms");

            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.GPSCoOrdinates).HasMaxLength(100);

            entity.HasOne(d => d.AssignedTo).WithMany(p => p.StockAuditStatusChanges)
                .HasForeignKey(d => d.AssignedToId)
                .HasConstraintName("FK_StockAuditStatusChange_Person");

            entity.HasOne(d => d.StockAudit).WithMany(p => p.StockAuditStatusChanges)
                .HasForeignKey(d => d.StockAuditId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockAuditStatusChange_StockAudit");

            entity.HasOne(d => d.StockAuditStatus).WithMany(p => p.StockAuditStatusChanges)
                .HasForeignKey(d => d.StockAuditStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockAuditStatusChange_StockAuditStatus");
        });

        modelBuilder.Entity<StockAuditType>(entity =>
        {
            entity.ToTable("StockAuditType", "wms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(100);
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
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.Notes)
                .HasMaxLength(250)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.TicketNo).HasMaxLength(150);
            entity.Property(e => e.TrackingNo).HasMaxLength(100);

            entity.HasOne(d => d.FromWarehouse).WithMany(p => p.StockTicketFromWarehouses)
                .HasForeignKey(d => d.FromWarehouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicket_FromWarehouse");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK_StockTicket_StockTicket");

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

        modelBuilder.Entity<StockTicketApprovalEvidence>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_StockTicketApprovalEvidence_1");

            entity.ToTable("StockTicketApprovalEvidence", "wms");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.ActionRequestUrl).HasMaxLength(250);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Note).HasMaxLength(250);

            entity.HasOne(d => d.ApprovalEvidenceStatus).WithMany(p => p.StockTicketApprovalEvidences)
                .HasForeignKey(d => d.ApprovalEvidenceStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketApprovalEvidence_ApprovalEvidenceStatus1");

            entity.HasOne(d => d.Person).WithMany(p => p.StockTicketApprovalEvidences)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketApprovalEvidence_Person");

            entity.HasOne(d => d.StockTicketApprovalHeader).WithMany(p => p.StockTicketApprovalEvidences)
                .HasForeignKey(d => d.StockTicketApprovalHeaderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketApprovalEvidence_StockTicketApprovalHeader");

            entity.HasOne(d => d.Warehouse).WithMany(p => p.StockTicketApprovalEvidences)
                .HasForeignKey(d => d.WarehouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketApprovalEvidence_Warehouse");
        });

        modelBuilder.Entity<StockTicketApprovalEvidenceChange>(entity =>
        {
            entity.ToTable("StockTicketApprovalEvidenceChange", "wms");

            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Note).HasMaxLength(250);

            entity.HasOne(d => d.ApprovalEvidenceStatus).WithMany(p => p.StockTicketApprovalEvidenceChanges)
                .HasForeignKey(d => d.ApprovalEvidenceStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketApprovalEvidenceChange_ApprovalEvidenceStatus");

            entity.HasOne(d => d.StockTicketApprovalEvidence).WithMany(p => p.StockTicketApprovalEvidenceChanges)
                .HasForeignKey(d => d.StockTicketApprovalEvidenceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketApprovalEvidenceChange_StockTicketApprovalEvidence");
        });

        modelBuilder.Entity<StockTicketApprovalHeader>(entity =>
        {
            entity.HasKey(e => e.StockTicketApprovalHeaderId).HasName("PK_StockTicketApprovalHeader_1");

            entity.ToTable("StockTicketApprovalHeader", "wms");

            entity.Property(e => e.StockTicketApprovalHeaderId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.StockTicketId).HasDefaultValueSql("(newsequentialid())");

            entity.HasOne(d => d.Approval).WithMany(p => p.StockTicketApprovalHeaders)
                .HasForeignKey(d => d.ApprovalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketApprovalHeader_Approval");
        });

        modelBuilder.Entity<StockTicketDocument>(entity =>
        {
            entity.HasKey(e => new { e.StockTicketId, e.DocumentId });

            entity.ToTable("StockTicketDocument", "wms");

            entity.HasOne(d => d.Document).WithMany(p => p.StockTicketDocuments)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketDocument_Document");

            entity.HasOne(d => d.StockTicket).WithMany(p => p.StockTicketDocuments)
                .HasForeignKey(d => d.StockTicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketDocument_StockTicket");
        });

        modelBuilder.Entity<StockTicketItem>(entity =>
        {
            entity.ToTable("StockTicketItem", "wms");

            entity.HasIndex(e => e.InventoryId, "IX_StockTicketItem_InventoryId");

            entity.HasIndex(e => e.StockTicketId, "IX_StockTicketItem_StockTicketId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Barcode)
                .HasMaxLength(250)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.Notes)
                .HasMaxLength(250)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.SerialNumber)
                .HasMaxLength(150)
                .HasDefaultValueSql("('')");

            entity.HasOne(d => d.Inventory).WithMany(p => p.StockTicketItems)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketItem_Inventory");

            entity.HasOne(d => d.StockTicket).WithMany(p => p.StockTicketItems)
                .HasForeignKey(d => d.StockTicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketItem_StockTicket");

            entity.HasOne(d => d.StockTicketItemStatus).WithMany(p => p.StockTicketItems)
                .HasForeignKey(d => d.StockTicketItemStatusId)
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

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<StockTicketStatusChange>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_StockTicketStatusChange_1");

            entity.ToTable("StockTicketStatusChange", "wms");

            entity.HasIndex(e => e.StockTicketId, "IX_StockTicketStatusChange_StockTicketId");

            entity.HasIndex(e => e.StockTicketStatusId, "IX_StockTicketStatusChange_StockTicketStatusId");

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
            entity.ToTable("StockTicketWorkflow", "wms");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description)
                .HasMaxLength(150)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.ExtendedActionTypeHandler)
                .HasMaxLength(150)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.ProcessTypeCode)
                .HasMaxLength(20)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.TypicalRoleType)
                .HasMaxLength(50)
                .HasDefaultValueSql("('')");

            entity.HasOne(d => d.FromStatus).WithMany(p => p.StockTicketWorkflowFromStatuses)
                .HasForeignKey(d => d.FromStatusId)
                .HasConstraintName("FK_StockTicketWorkflow_StockTicketStatus");

            entity.HasOne(d => d.NoteType).WithMany(p => p.StockTicketWorkflows)
                .HasForeignKey(d => d.NoteTypeId)
                .HasConstraintName("FK_StockTicketWorkflow_StockTicketType");

            entity.HasOne(d => d.StockTicketWorkflowAction).WithMany(p => p.StockTicketWorkflows)
                .HasForeignKey(d => d.StockTicketWorkflowActionId)
                .HasConstraintName("FK_StockTicketWorkflow_StockTicketWorkflowAction");

            entity.HasOne(d => d.ToStatus).WithMany(p => p.StockTicketWorkflowToStatuses)
                .HasForeignKey(d => d.ToStatusId)
                .HasConstraintName("FK_StockTicketWorkflow_StockTicketStatus1");

            entity.HasOne(d => d.WarehouseType).WithMany(p => p.StockTicketWorkflows)
                .HasForeignKey(d => d.WarehouseTypeID)
                .HasConstraintName("FK_StockTicketWorkflow_WarehouseType");

            entity.HasOne(d => d.Workflow).WithMany(p => p.StockTicketWorkflows)
                .HasForeignKey(d => d.WorkflowId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTicketWorkflow_Workflow");
        });

        modelBuilder.Entity<StockTicketWorkflowAction>(entity =>
        {
            entity.ToTable("StockTicketWorkflowAction", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<StockTransaction>(entity =>
        {
            entity.ToTable("StockTransaction", "wms");

            entity.HasIndex(e => e.StockTicketId, "IX_StockTransaction_StockTicketId");

            entity.HasIndex(e => e.WareHouseId, "IX_StockTransaction_WareHouseId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Inventory).WithMany(p => p.StockTransactions)
                .HasForeignKey(d => d.InventoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTransaction_Inventory");

            entity.HasOne(d => d.StockTicket).WithMany(p => p.StockTransactions)
                .HasForeignKey(d => d.StockTicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTransaction_StockTicket");

            entity.HasOne(d => d.WareHouse).WithMany(p => p.StockTransactions)
                .HasForeignKey(d => d.WareHouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockTransaction_Warehouse");
        });

        modelBuilder.Entity<StoreType>(entity =>
        {
            entity.ToTable("StoreType", "crm");

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Suburb>(entity =>
        {
            entity.ToTable("Suburb", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.CultureInfo).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(100);

            entity.HasOne(d => d.Province).WithMany(p => p.Suburbs)
                .HasForeignKey(d => d.ProvinceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Suburb_Province");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.CompanyId);

            entity.ToTable("Supplier", "crm");

            entity.Property(e => e.CompanyId).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(100);

            entity.HasOne(d => d.Company).WithOne(p => p.Supplier)
                .HasForeignKey<Supplier>(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Supplier_Company");
        });

        modelBuilder.Entity<TbldberrorLog>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TbldberrorLog");

            entity.Property(e => e.DbErrorDate).HasColumnType("datetime");
            entity.Property(e => e.DbErrorId).ValueGeneratedOnAdd();
            entity.Property(e => e.DbErrorLocation)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DbErrorMsg).IsUnicode(false);
        });

        modelBuilder.Entity<TellerSST>(entity =>
        {
            entity.ToTable("TellerSST", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(20);
        });

        modelBuilder.Entity<TellerType>(entity =>
        {
            entity.ToTable("TellerType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<TemplateName>(entity =>
        {
            entity.ToTable("TemplateName");

            entity.Property(e => e.Code).HasMaxLength(10);
            entity.Property(e => e.Created).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.Modified).HasColumnType("datetime");
        });

        modelBuilder.Entity<TerminalType>(entity =>
        {
            entity.ToTable("TerminalType", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Title>(entity =>
        {
            entity.ToTable("Title", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<UOM>(entity =>
        {
            entity.ToTable("UOM", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);

            entity.HasOne(d => d.UOMCategory).WithMany(p => p.UOMs)
                .HasForeignKey(d => d.UOMCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UOM_UOMCategory");
        });

        modelBuilder.Entity<UOMCategory>(entity =>
        {
            entity.ToTable("UOMCategory", "wms");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.ToTable("UserProfile", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<VATType>(entity =>
        {
            entity.ToTable("VATType");

            entity.Property(e => e.Created).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.Modified).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(30);
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.ToTable("Vehicle", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Make).HasMaxLength(200);
            entity.Property(e => e.Model).HasMaxLength(200);
            entity.Property(e => e.PurchasePrice).HasColumnType("money");
            entity.Property(e => e.RegistrationNumber).HasMaxLength(20);
            entity.Property(e => e.ServiceRequirements).HasMaxLength(100);
            entity.Property(e => e.VINNumber).HasMaxLength(50);

            entity.HasOne(d => d.FleetType).WithMany(p => p.Vehicles)
                .HasForeignKey(d => d.FleetTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vehicle_FleetType");

            entity.HasOne(d => d.FuelType).WithMany(p => p.Vehicles)
                .HasForeignKey(d => d.FuelTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vehicle_FuelType");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Vehicles)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vehicle_Company");

            entity.HasOne(d => d.VehicleStatus).WithMany(p => p.Vehicles)
                .HasForeignKey(d => d.VehicleStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vehicle_VehicleStatus");
        });

        modelBuilder.Entity<VehicleAllocation>(entity =>
        {
            entity.ToTable("VehicleAllocation", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("((1))");

            entity.HasOne(d => d.Driver).WithMany(p => p.VehicleAllocations)
                .HasForeignKey(d => d.DriverId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleAllocation_Person");

            entity.HasOne(d => d.FleetType).WithMany(p => p.VehicleAllocations)
                .HasForeignKey(d => d.FleetTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleAllocation_FleetType");

            entity.HasOne(d => d.Region).WithMany(p => p.VehicleAllocations)
                .HasForeignKey(d => d.RegionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleAllocation_Region");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.VehicleAllocations)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleAllocation_Vehicle");
        });

        modelBuilder.Entity<VehicleFuel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Fuel");

            entity.ToTable("VehicleFuel", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.PurchasePrice).HasColumnType("money");
            entity.Property(e => e.PurchaseQuantity).HasColumnType("numeric(18, 2)");

            entity.HasOne(d => d.Driver).WithMany(p => p.VehicleFuels)
                .HasForeignKey(d => d.DriverId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleFuel_Person");

            entity.HasOne(d => d.FuelType).WithMany(p => p.VehicleFuels)
                .HasForeignKey(d => d.FuelTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleFuel_FuelType");

            entity.HasOne(d => d.Supplier).WithMany(p => p.VehicleFuels)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleFuel_Company");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.VehicleFuels)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleFuel_Vehicle");
        });

        modelBuilder.Entity<VehicleRepair>(entity =>
        {
            entity.ToTable("VehicleRepair", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.RepairCost).HasColumnType("money");

            entity.HasOne(d => d.Driver).WithMany(p => p.VehicleRepairs)
                .HasForeignKey(d => d.DriverId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleRepair_Person");

            entity.HasOne(d => d.Supplier).WithMany(p => p.VehicleRepairs)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleRepair_Company");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.VehicleRepairs)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleRepair_Vehicle");
        });

        modelBuilder.Entity<VehicleReturn>(entity =>
        {
            entity.ToTable("VehicleReturn", "crm");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("((1))");

            entity.HasOne(d => d.Allocation).WithMany(p => p.VehicleReturns)
                .HasForeignKey(d => d.AllocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleReturn_VehicleAllocation");
        });

        modelBuilder.Entity<VehicleStatus>(entity =>
        {
            entity.ToTable("VehicleStatus", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(120);
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<WHTClass>(entity =>
        {
            entity.ToTable("WHTClass", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.WHTSalesAmount).HasDefaultValueSql("((0.00))");
            entity.Property(e => e.WHTValidationAmount).HasDefaultValueSql("((0.00))");

            entity.HasOne(d => d.WHTType).WithMany(p => p.WHTClasses)
                .HasForeignKey(d => d.WHTTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WHTClass_WHTType");
        });

        modelBuilder.Entity<WHTType>(entity =>
        {
            entity.ToTable("WHTType", "crm");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });

        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.ToTable("Warehouse", "wms");

            entity.HasIndex(e => e.PersonId, "IX_WH_PersonId")
                .IsUnique()
                .HasFilter("([PersonId] IS NOT NULL)");

            entity.HasIndex(e => e.WarehouseTypeId, "IX_Warehouse_WarehouseTypeId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CanDispatch)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.CanReceive)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.GPSLocation)
                .HasMaxLength(200)
                .HasDefaultValueSql("('')");
            entity.Property(e => e.Notes).HasMaxLength(200);

            entity.HasOne(d => d.Company).WithMany(p => p.Warehouses)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Warehouse_Company");

            entity.HasOne(d => d.ParentWarehouse).WithMany(p => p.InverseParentWarehouse)
                .HasForeignKey(d => d.ParentWarehouseId)
                .HasConstraintName("FK_Warehouse_Warehouse");

            entity.HasOne(d => d.Person).WithOne(p => p.Warehouse)
                .HasForeignKey<Warehouse>(d => d.PersonId)
                .HasConstraintName("FK_Warehouse_Person");

            entity.HasOne(d => d.Region).WithMany(p => p.Warehouses)
                .HasForeignKey(d => d.RegionId)
                .HasConstraintName("FK_Warehouse_Region");

            entity.HasOne(d => d.WarehouseType).WithMany(p => p.Warehouses)
                .HasForeignKey(d => d.WarehouseTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Warehouse_WarehouseType");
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
            entity.ToTable("Workflow", "wrkflw");

            entity.HasIndex(e => e.WorkflowTypeId, "IX_Workflow_WorkflowTypeId");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.WorkflowType).WithMany(p => p.Workflows)
                .HasForeignKey(d => d.WorkflowTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Workflow_WorkflowType");
        });

        modelBuilder.Entity<WorkflowType>(entity =>
        {
            entity.ToTable("WorkflowType", "wrkflw");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description).HasMaxLength(100);
        });
        
        modelBuilder.Entity<vwFleetManagement>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwFleetManagement");

            entity.Property(e => e.CreatedBy).HasMaxLength(201);
            entity.Property(e => e.Driver).HasMaxLength(201);
            entity.Property(e => e.DriverFirstName).HasMaxLength(100);
            entity.Property(e => e.DriverSurname).HasMaxLength(100);
            entity.Property(e => e.FleetType).HasMaxLength(120);
            entity.Property(e => e.FuelType).HasMaxLength(120);
            entity.Property(e => e.PurchasePrice).HasColumnType("money");
            entity.Property(e => e.Region).HasMaxLength(100);
            entity.Property(e => e.RepairCost).HasColumnType("money");
            entity.Property(e => e.TypeDescription)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Vehicle).HasMaxLength(422);
            entity.Property(e => e.VehicleMake).HasMaxLength(200);
            entity.Property(e => e.VehicleModel).HasMaxLength(200);
            entity.Property(e => e.VehicleRegistrationNumber).HasMaxLength(20);
        });

        modelBuilder.Entity<vw_IDS_Person>(entity =>
        {
            //*****Updated Key to IDS_USR_SUB****
            entity.HasKey(e => e.ids_usr_sub);

            entity
                .ToView("vw_IDS_Person");

            entity.Property(e => e.ContactNumber).HasMaxLength(20);
            entity.Property(e => e.DOB).HasColumnType("datetime");
            entity.Property(e => e.Department).HasMaxLength(50);
            entity.Property(e => e.EmailAddress).HasMaxLength(150);
            entity.Property(e => e.EmployeeNumber).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.IDNumber).HasMaxLength(50);
            entity.Property(e => e.Id).HasMaxLength(450);
            entity.Property(e => e.OtherName).HasMaxLength(100);
            entity.Property(e => e.PassportExpiryDate).HasColumnType("date");
            entity.Property(e => e.PassportNumber).HasMaxLength(50);
            entity.Property(e => e.PermitConditions).HasMaxLength(150);
            entity.Property(e => e.PermitDateIssued).HasColumnType("datetime");
            entity.Property(e => e.PermitExpiryDate).HasColumnType("date");
            entity.Property(e => e.PermitType).HasMaxLength(150);
            entity.Property(e => e.Surname).HasMaxLength(100);
            entity.Property(e => e.mig_pers_type).HasMaxLength(50);
        });

        modelBuilder.Entity<VehicleFuelSlipDocument>(entity =>
        {
            entity.ToTable("VehicleFuelSlipDocument", "crm");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Document).WithMany(p => p.VehicleFuelSlipDocuments)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleFuelSlipDocument_Document");

            entity.HasOne(d => d.VehicleFuel).WithMany(p => p.VehicleFuelSlipDocuments)
                .HasForeignKey(d => d.VehicleFuelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleFuelSlipDocument_VehicleFuel");

        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
