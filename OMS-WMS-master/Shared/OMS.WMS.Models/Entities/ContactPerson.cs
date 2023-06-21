using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class ContactPerson
{
    public Guid Id { get; set; }

    public int ContactTypeId { get; set; }

    public int TitleId { get; set; }

    public int? GenderId { get; set; }

    public string FirstName { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public string Designation { get; set; } = null!;

    public string Salutation { get; set; } = null!;

    public string Discriminator { get; set; } = null!;

    public Guid DiscriminatorId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<ContactDetail> ContactDetails { get; } = new List<ContactDetail>();

    public virtual ContactType ContactType { get; set; } = null!;

    public virtual Gender? Gender { get; set; }

    public virtual ICollection<Courier> Couriers { get; } = new List<Courier>();

    public virtual ICollection<Retailer> Retailers { get; } = new List<Retailer>();

    public virtual ICollection<Supplier> Suppliers { get; } = new List<Supplier>();

    public virtual ICollection<Warehouse> Warehouses { get; } = new List<Warehouse>();
}
