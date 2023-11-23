using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class JobCardCaseDetail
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

    public virtual JobCard JobCard { get; set; } = null!;
}
