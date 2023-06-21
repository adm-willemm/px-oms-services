using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class Address
{
    public Guid Id { get; set; }

    public int AddressTypeId { get; set; }

    public Guid RegionId { get; set; }

    public string Line1 { get; set; } = null!;

    public string Line2 { get; set; } = null!;

    public string Line3 { get; set; } = null!;

    public string Line4 { get; set; } = null!;

    public string PostalCode { get; set; } = null!;

    public string GPSCoOrdinates { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual AddressType AddressType { get; set; } = null!;

    public virtual Region Region { get; set; } = null!;

    public virtual ICollection<Courier> Couriers { get; } = new List<Courier>();

    public virtual ICollection<Retailer> Retailers { get; } = new List<Retailer>();

    public virtual ICollection<Supplier> Suppliers { get; } = new List<Supplier>();

    public virtual ICollection<Warehouse> Warehouses { get; } = new List<Warehouse>();
}
