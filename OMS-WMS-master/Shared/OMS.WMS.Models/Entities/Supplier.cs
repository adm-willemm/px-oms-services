using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class Supplier
{
    public Guid Id { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<Product> Products { get; } = new List<Product>();

    public virtual ICollection<PurchaseRequisition> PurchaseRequisitions { get; } = new List<PurchaseRequisition>();

    public virtual ICollection<SupplierDocument> SupplierDocuments { get; } = new List<SupplierDocument>();

    public virtual ICollection<Address> Addresses { get; } = new List<Address>();

    public virtual ICollection<ContactPerson> ContactPeople { get; } = new List<ContactPerson>();
}
