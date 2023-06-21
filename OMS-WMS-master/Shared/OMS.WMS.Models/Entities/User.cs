using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class User
{
    public Guid Id { get; set; }

    public int UserTypeId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string HashedIDNumber { get; set; } = null!;

    public string Department { get; set; } = null!;

    public double ApprovalWeight { get; set; }

    public string CellNo { get; set; } = null!;

    public string EMail { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CRMCaseAssignedToUser> CRMCaseAssignedToUsers { get; } = new List<CRMCaseAssignedToUser>();

    public virtual ICollection<Document> Documents { get; } = new List<Document>();

    public virtual ICollection<JobCard> JobCards { get; } = new List<JobCard>();

    public virtual ICollection<MobileWarehouse> MobileWarehouses { get; } = new List<MobileWarehouse>();

    public virtual UserType UserType { get; set; } = null!;

    public virtual ICollection<CRMTeam> CRMTeams { get; } = new List<CRMTeam>();

    public virtual ICollection<Device> Devices { get; } = new List<Device>();

    public virtual ICollection<Warehouse> Warehouses { get; } = new List<Warehouse>();
}
