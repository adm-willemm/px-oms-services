
namespace BuildingBlocks.Domain.Filters;

public class GetStockTicketsFilter
{
    public int? StockTicketTypeId { get; set; } = null;
    public int? StockTicketStatusId { get; set; } = null;
    public bool? IsActive { get; set; } = null;
    public string TryMatch { get; set; } = "";
    public string Description { get; set; } = "";

    public string TrackingNo { get; set; } = "";

    public string TicketNo { get; set; } = "";

    public Guid? FromWarehouseId { get; set; } = null;
    public Guid? ToWarehouseId { get; set; } = null;

    public string FromWarehouseName { get; set; } = "";

    public string ToWarehouseName { get; set; } = "";

    public bool MustApplyFilter()
    {
        return
            this.FromWarehouseId.HasValue && (this.FromWarehouseId.Value != null) ||
            this.ToWarehouseId.HasValue && (this.ToWarehouseId.Value != null) ||
            this.StockTicketTypeId.HasValue && (this.StockTicketTypeId.Value != null) ||
            this.StockTicketStatusId.HasValue && (this.StockTicketStatusId.Value != null) ||
            this.IsActive.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.TrackingNo) ||
            !string.IsNullOrEmpty(this.Description) ||
             !string.IsNullOrEmpty(this.FromWarehouseName) ||
              !string.IsNullOrEmpty(this.ToWarehouseName) ||
            !string.IsNullOrEmpty(this.TicketNo);
    }
}

public class GetStockTicketWorkflowsFilter
{
    public Guid? WorkflowId { get; set; } = null;
    public int? WarehouseTypeId { get; set; } = null;
    public bool? IsActive { get; set; } = null;
    public string TryMatch { get; set; } = "";
    public string ProcessTypeCode { get; set; } = "";

    public string TypicalRoleType { get; set; } = "";

    public int? FromStatusId { get; set; } = null;
    public int? StockTicketWorkflowActionId { get; set; } = null;

    public int? ToStatusId { get; set; } = null;

    public string Description { get; set; } = "";

    public string ExtendedActionTypeHandler { get; set; } = "";

    public int? StockTicketTypeId { get; set; } = null;

    public bool? RequireApproval { get; set; } = null;

    public bool? WriteTransaction { get; set; } = null;

    public int? TransactEndPoint { get; set; } = null;
    public bool? CanEdit { get; set; } = null;


    public bool MustApplyFilter()
    {
        return
            this.WorkflowId.HasValue && (this.WorkflowId.Value != null) ||
            this.WarehouseTypeId.HasValue && (this.WarehouseTypeId.Value != null) ||
             this.FromStatusId.HasValue && (this.FromStatusId.Value != null) ||
              this.StockTicketWorkflowActionId.HasValue && (this.StockTicketWorkflowActionId.Value != null) ||
               this.ToStatusId.HasValue && (this.ToStatusId.Value != null) ||
               this.StockTicketTypeId.HasValue && (this.StockTicketTypeId.Value != null) ||
            this.IsActive.HasValue ||
            this.RequireApproval.HasValue ||
            this.WriteTransaction.HasValue ||
            this.TransactEndPoint.HasValue && (this.TransactEndPoint.Value != null) ||
            this.CanEdit.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.ProcessTypeCode) ||
            !string.IsNullOrEmpty(this.Description) ||
            !string.IsNullOrEmpty(this.ExtendedActionTypeHandler) ||
            !string.IsNullOrEmpty(this.TypicalRoleType);
    }
}

public class GetCRMCaseWorkflowsFilter
{
    public Guid? WorkflowId { get; set; } = null;

    public int? CRMCaseTypeId { get; set; } = null;
    public int? CRMRequestTypeId { get; set; } = null;
    public bool? IsActive { get; set; } = null;
    public string TryMatch { get; set; } = "";
    public string StepName { get; set; } = "";

    public string Action { get; set; } = "";

    public int? FromStatusId { get; set; } = null;

    public Guid? CompanyId { get; set; } = null;

    public int? ToStatusId { get; set; } = null;

    public string TypicalRoleType { get; set; } = "";

    public int? CRMCaseWorkFlowActionId { get; set; } = null;

    public string Description { get; set; } = "";

    public string ExtendedActionTypeHandler { get; set; } = "";

    public bool? RequireApproval { get; set; } = null;

    public bool? WriteTransaction { get; set; } = null;

    public bool? CanEdit { get; set; } = null;

    public string ProcessTypeCode { get; set; } = "";


    public bool MustApplyFilter()
    {
        return
            this.WorkflowId.HasValue && (this.WorkflowId.Value != null) ||
            this.CRMCaseTypeId.HasValue && (this.CRMCaseTypeId.Value != null) ||
            this.CRMRequestTypeId.HasValue && (this.CRMRequestTypeId.Value != null) ||
            this.CRMCaseWorkFlowActionId.HasValue && (this.CRMCaseWorkFlowActionId.Value != null) ||
             this.FromStatusId.HasValue && (this.FromStatusId.Value != null) ||
              this.CompanyId.HasValue && (this.CompanyId.Value != null) ||
               this.ToStatusId.HasValue && (this.ToStatusId.Value != null) ||
            this.IsActive.HasValue ||
            this.RequireApproval.HasValue ||
            this.WriteTransaction.HasValue ||
            this.CanEdit.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.StepName) ||
            !string.IsNullOrEmpty(this.Action) ||
             !string.IsNullOrEmpty(this.ProcessTypeCode) ||
            !string.IsNullOrEmpty(this.Description) ||
            !string.IsNullOrEmpty(this.ExtendedActionTypeHandler) ||
            !string.IsNullOrEmpty(this.TypicalRoleType);
    }
}

public class GetCRMDocumentFilter
{
    public Guid? CrmCaseId { get; set; } = null;
    public Guid? DocumentId { get; set; } = null;
    public Guid? ReferenceNo { get; set; } = null;    


    public bool MustApplyFilter()
    {
        return
            this.CrmCaseId.HasValue && (this.CrmCaseId.Value != null) ||
            this.DocumentId.HasValue && (this.DocumentId.Value != null) ||
             this.ReferenceNo.HasValue && (this.ReferenceNo.Value != null);
    }
}

public class GetStockTicketItemsFilter
{
    public Guid? StockTicketId { get; set; } = null;
    public string StockTicketDescription { get; set; } = "";
    public Guid? InventoryId { get; set; } = null;
    public int? StockTicketItemStatusId { get; set; } = null;
    public int? Quantity { get; set; } = null;
    public bool? IsActive { get; set; } = null;

    public bool? IsDeleted { get; set; } = null;
    public string TryMatch { get; set; } = "";
    public string ProductName { get; set; } = "";



    public bool MustApplyFilter()
    {
        return
            this.StockTicketId.HasValue && (this.StockTicketId.Value != null) ||
            this.InventoryId.HasValue && (this.InventoryId.Value != null) ||
            this.StockTicketId.HasValue && (this.StockTicketId.Value != null) ||
            this.StockTicketItemStatusId.HasValue && (this.StockTicketItemStatusId.Value != null) ||
            this.IsActive.HasValue ||
            this.IsDeleted.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.ProductName) ||
            !string.IsNullOrEmpty(this.StockTicketDescription);
    }
}

public class GetWarehouseLocationsFilter
{
    public Guid? WarehouseId { get; set; } = null;

    public Guid? WarehouseLocationId { get; set; } = null;
    public string Code { get; set; } = "";
    public string Description { get; set; } = "";

    public string Store { get; set; } = "";

    public string BinNumber { get; set; } = "";

    public bool? IsActive { get; set; } = null;

    public bool? IsDeleted { get; set; } = null;
    public string TryMatch { get; set; } = "";
    public string WarehouseName { get; set; } = "";

    public string WarehouseCode { get; set; } = "";



    public bool MustApplyFilter()
    {
        return
            this.WarehouseId.HasValue && (this.WarehouseId.Value != null) ||
            this.WarehouseLocationId.HasValue && (this.WarehouseLocationId.Value != null) ||
            this.IsActive.HasValue ||
            this.IsDeleted.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.WarehouseName) ||
            !string.IsNullOrEmpty(this.WarehouseCode) ||
            !string.IsNullOrEmpty(this.Description) ||
            !string.IsNullOrEmpty(this.Store) ||
            !string.IsNullOrEmpty(this.BinNumber) ||
            !string.IsNullOrEmpty(this.Code);
    }
}

public class GetWarehousesFilter
{
    public Guid[] WarehouseId { get; set; } = new Guid[] { };
    public Guid? CompanyId { get; set; } = null;
    public Guid CurrentUserId { get; set; } = Guid.Empty;
    public string CompanyName { get; set; } = "";
    public Guid? RegionId { get; set; } = null;

    public string RegionName { get; set; } = "";

    public int? WarehouseTypeId { get; set; } = null;

    public string Code { get; set; } = "";

    public string Description { get; set; } = "";

    public bool? CanReceivePR { get; set; } = null;
    public bool? CanReceive { get; set; } = null;

    public bool? CanDispatch { get; set; } = null;

    public bool? AllowBuyInto { get; set; } = null;

    public bool? AllowSellFrom { get; set; } = null;

    public bool? AllowNegativeStock { get; set; } = null;

    public bool? AllowBinLocations { get; set; } = null;

    public bool? IsActive { get; set; } = null;

    public bool? IsDeleted { get; set; } = null;
    public string TryMatch { get; set; } = "";

    public Guid? ReferenceId { get; set; } = null;

    public int? ProvinceId { get; set; }

    public string RetailerId { get; set; } = "";

    public bool MustApplyFilter()
    {
        return
            !this.CurrentUserId.Equals(Guid.Empty) ||
            this.WarehouseId.Length>0 && WarehouseId.All(e => !e.Equals(Guid.Empty)) ||
            this.CompanyId.HasValue && (this.CompanyId.Value != null) ||
            this.ReferenceId.HasValue && (this.ReferenceId.Value != null) ||
            this.RegionId.HasValue && (this.RegionId.Value != null) ||
            this.WarehouseTypeId.HasValue && (this.WarehouseTypeId.Value != null) ||
            this.ProvinceId.HasValue && (this.ProvinceId.Value > 0) ||
            this.IsActive.HasValue ||
            this.IsDeleted.HasValue ||
            this.CanReceivePR.HasValue ||
            this.CanReceive.HasValue ||
            this.CanDispatch.HasValue ||
            this.AllowBuyInto.HasValue ||
            this.AllowSellFrom.HasValue ||
            this.AllowNegativeStock.HasValue ||
            this.AllowBinLocations.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.Code) ||
             !string.IsNullOrEmpty(this.Description) ||
                 !string.IsNullOrEmpty(this.CompanyName) ||
            !string.IsNullOrEmpty(this.RegionName) ||
            !string.IsNullOrEmpty(this.RetailerId);
    }
}

public class GetPersonsFilter
{
    public Guid[] CompanyId { get; set; } = new Guid[] { };
    public string TryMatch { get; set; } = "";

    public string FirstName { get; set; } = "";
    public string Surname { get; set; } = "";
    public string OtherName { get; set; } = "";

    public string EmployeeNumber { get; set; } = "";

    public string CompanyName { get; set; } = "";

    public string IDNumber { get; set; } = "";

    public string PassportNumber { get; set; } = "";

    public string Department { get; set; } = "";

    public int? DesignationId { get; set; } = null;

    public int? GenderId { get; set; } = null;

    public int? TitleId { get; set; } = null;

    public DateTime? DateOfBirth { get; set; }

    public bool? IsActive { get; set; } = null;
    public int? ContextId { get; set; } = null;

    public bool MustApplyFilter()
    {
        return 
            CompanyId.Length > 0 && CompanyId.All(e => !e.Equals(Guid.Empty)) ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            this.IsActive.HasValue ||
            this.ContextId.HasValue ||
            this.DesignationId.HasValue && (this.DesignationId.Value > 0) ||
            this.GenderId.HasValue && (this.GenderId.Value > 0) ||
            this.TitleId.HasValue && (this.TitleId.Value > 0) ||
            this.IsActive.HasValue ||
            this.DateOfBirth.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.FirstName) ||
            !string.IsNullOrEmpty(this.Surname) ||
            !string.IsNullOrEmpty(this.OtherName) ||
            !string.IsNullOrEmpty(this.EmployeeNumber) ||
            !string.IsNullOrEmpty(this.CompanyName) ||
            !string.IsNullOrEmpty(this.IDNumber) ||
            !string.IsNullOrEmpty(this.PassportNumber) ||
            !string.IsNullOrEmpty(this.Department);
    }
}
public class GetMagisterialDistrictsFilter
{
    public string TryMatch { get; set; } = "";

    public string Code { get; set; } = "";
    public string Description { get; set; } = "";
    public string Seat { get; set; } = "";

    public string MIIFClass { get; set; } = "";

    public double? Area { get; set; }

    public double? Population { get; set; }

    public double? Density { get; set; }

    public bool? IsDistrict { get; set; }

    public bool? IsMetro { get; set; }

    public int? ProvinceId { get; set; }

    public int? ParentDistrictId { get; set; }

    public bool? IsActive { get; set; } = null;


    public bool MustApplyFilter()
    {
        return

            !string.IsNullOrEmpty(this.TryMatch) ||
            this.ProvinceId.HasValue && (this.ProvinceId.Value > 0) ||
            this.ParentDistrictId.HasValue && (this.ParentDistrictId.Value > 0) ||
            this.IsDistrict.HasValue ||
            this.IsMetro.HasValue ||
            this.IsActive.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.Code) ||
            !string.IsNullOrEmpty(this.Description) ||
            !string.IsNullOrEmpty(this.Seat) ||
            !string.IsNullOrEmpty(this.MIIFClass) ||
            this.Area.HasValue ||
            this.Population.HasValue ||
            this.Density.HasValue;
    }
}
public class GetCompanyWorkflowsFilter
{
    public Guid? WorkflowId { get; set; } = null;
    public bool? IsActive { get; set; } = null;
    public string TryMatch { get; set; } = "";
    public string ProcessTypeCode { get; set; } = "";

    public int? FromStatusId { get; set; } = null;
    public int? CompanyWorkflowActionId { get; set; } = null;

    public int? ToStatusId { get; set; } = null;

    public string Description { get; set; } = "";

    public string ExtendedActionTypeHandler { get; set; } = "";

    public int? StockTicketTypeId { get; set; } = null;

    public bool? RequireApproval { get; set; } = null;

    public bool? WriteTransaction { get; set; } = null;

    public int? TransactEndPoint { get; set; } = null;
    public int? ContextId { get; set; }


    public bool MustApplyFilter()
    {
        return
            this.WorkflowId.HasValue && (this.WorkflowId.Value != null) ||
             this.FromStatusId.HasValue && (this.FromStatusId.Value != null) ||
              this.CompanyWorkflowActionId.HasValue && (this.CompanyWorkflowActionId.Value != null) ||
               this.ToStatusId.HasValue && (this.ToStatusId.Value != null) ||
               this.StockTicketTypeId.HasValue && (this.StockTicketTypeId.Value != null) ||
            this.IsActive.HasValue ||
            this.RequireApproval.HasValue ||
            this.WriteTransaction.HasValue ||
            this.TransactEndPoint.HasValue && (this.TransactEndPoint.Value != null) ||
            this.ContextId.HasValue && (this.ContextId.Value != null) ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.ProcessTypeCode) ||
            !string.IsNullOrEmpty(this.Description) ||
            !string.IsNullOrEmpty(this.ExtendedActionTypeHandler);
    }
}

public class GetJobCardWorkflowsFilter
{
    public Guid? WorkflowId { get; set; } = null;
    public int? WarehouseTypeId { get; set; } = null;
    public bool? IsActive { get; set; } = null;
    public string TryMatch { get; set; } = "";
    public string ProcessTypeCode { get; set; } = "";

    public string TypicalRoleType { get; set; } = "";

    public int? FromStatusId { get; set; } = null;
    public int? JobCardWorkflowActionId { get; set; } = null;

    public int? ToStatusId { get; set; } = null;

    public string Description { get; set; } = "";

    public string ExtendedActionTypeHandler { get; set; } = "";

    public int? JobCardTypeId { get; set; } = null;

    public bool? RequireApproval { get; set; } = null;

    public bool? WriteTransaction { get; set; } = null;

    public int? TransactEndPoint { get; set; } = null;
    public bool? CanEdit { get; set; } = null;


    public bool MustApplyFilter()
    {
        return
            this.WorkflowId.HasValue && (this.WorkflowId.Value != null) ||
            this.WarehouseTypeId.HasValue && (this.WarehouseTypeId.Value != null) ||
             this.FromStatusId.HasValue && (this.FromStatusId.Value != null) ||
              this.JobCardWorkflowActionId.HasValue && (this.JobCardWorkflowActionId.Value != null) ||
               this.ToStatusId.HasValue && (this.ToStatusId.Value != null) ||
               this.JobCardTypeId.HasValue && (this.JobCardTypeId.Value != null) ||
            this.IsActive.HasValue ||
            this.RequireApproval.HasValue ||
            this.WriteTransaction.HasValue ||
            this.TransactEndPoint.HasValue && (this.TransactEndPoint.Value != null) ||
            this.CanEdit.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.ProcessTypeCode) ||
            !string.IsNullOrEmpty(this.Description) ||
            !string.IsNullOrEmpty(this.ExtendedActionTypeHandler) ||
            !string.IsNullOrEmpty(this.TypicalRoleType);
    }
}

public class GetCRMCaseClassificationFilter
{

    public int? ReporterTypeId { get; set; }

    public int? RequestTypeId { get; set; }

    public int? CategoryId { get; set; }

    public int? ChannelId { get; set; }


    public bool MustApplyFilter()
    {
        return

             (this.ReporterTypeId.HasValue && this.ReporterTypeId.Value != -1) ||
             (this.RequestTypeId.HasValue && this.RequestTypeId.Value != -1) ||
             (this.CategoryId.HasValue && this.CategoryId.Value != -1) ||
             (this.ChannelId.HasValue && this.ChannelId.Value != -1);
    }
}

public class GetStockAuditsFilter
{
    public int? StockAuditTypeId { get; set; } = null;
    public int? StockAuditStatusId { get; set; } = null;
    public bool? IsActive { get; set; } = null;
    public string TryMatch { get; set; } = "";

    public string RetailerId { get; set; } = "";
    public Guid? WarehouseId { get; set; } = null;
    public string WarehouseName { get; set; } = "";

    public Guid? CRMTeamId { get; set; } = null;
    public Guid? AssignedToId { get; set; } = null;

    public string AssignedToFirstName { get; set; } = "";

    public string AssignedToSurname { get; set; } = "";

    public Guid? RegionId { get; set; } = null;

    public string RegionName { get; set; } = "";

    public int? WarehouseTypeId { get; set; } = null;


    public bool MustApplyFilter()
    {
        return

            this.WarehouseId.HasValue && (this.WarehouseId.Value != null) ||
            this.CRMTeamId.HasValue && (this.CRMTeamId.Value != null) ||
            this.AssignedToId.HasValue && (this.AssignedToId.Value != null) ||
            this.RegionId.HasValue && (this.RegionId.Value != null) ||
            this.StockAuditTypeId.HasValue && (this.StockAuditTypeId.Value != null) ||
            this.StockAuditStatusId.HasValue && (this.StockAuditStatusId.Value != null) ||
            this.WarehouseTypeId.HasValue && (this.WarehouseTypeId.Value != null) ||
            this.IsActive.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.WarehouseName) ||
            !string.IsNullOrEmpty(this.AssignedToFirstName) ||
            !string.IsNullOrEmpty(this.AssignedToSurname) ||
            !string.IsNullOrEmpty(this.RetailerId) ||
            !string.IsNullOrEmpty(this.RegionName);
    }
}
