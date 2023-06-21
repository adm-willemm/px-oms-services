using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class Retailer
{
    public Guid Id { get; set; }

    public Guid RegionId { get; set; }

    public int RetailerStatusId { get; set; }

    public Guid? ReportToRetailerId { get; set; }

    public Guid? BillToRetailerId { get; set; }

    public string RetailerId { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string RetailerName { get; set; } = null!;

    public string TradingAs { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CRMCase> CRMCases { get; } = new List<CRMCase>();

    public virtual ICollection<Retailer> InverseReportToRetailer { get; } = new List<Retailer>();

    public virtual Region Region { get; set; } = null!;

    public virtual Retailer? ReportToRetailer { get; set; }

    public virtual ICollection<RetailerDocument> RetailerDocuments { get; } = new List<RetailerDocument>();

    public virtual RetailerInfo? RetailerInfo { get; set; }

    public virtual ICollection<RetailerNote> RetailerNotes { get; } = new List<RetailerNote>();

    public virtual RetailerStatus RetailerStatus { get; set; } = null!;

    public virtual ICollection<RetailerTeller> RetailerTellers { get; } = new List<RetailerTeller>();

    public virtual ICollection<RetailerTerminal> RetailerTerminals { get; } = new List<RetailerTerminal>();

    public virtual ICollection<RetailerWarehouse> RetailerWarehouses { get; } = new List<RetailerWarehouse>();

    public virtual ICollection<Address> Addresses { get; } = new List<Address>();

    public virtual ICollection<ContactPerson> ContactPeople { get; } = new List<ContactPerson>();
}
