using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class Courier
{
    public Guid Id { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public bool HasSLA { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CourierDriver> CourierDrivers { get; } = new List<CourierDriver>();

    public virtual ICollection<CourierWarehouse> CourierWarehouses { get; } = new List<CourierWarehouse>();

    public virtual ICollection<Address> Addresses { get; } = new List<Address>();

    public virtual ICollection<ContactPerson> ContactPeople { get; } = new List<ContactPerson>();
}
