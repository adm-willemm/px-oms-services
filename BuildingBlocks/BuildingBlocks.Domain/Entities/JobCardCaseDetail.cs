using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class JobCardCaseDetail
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

    public virtual JobCard JobCard { get; set; } = null!;
}
