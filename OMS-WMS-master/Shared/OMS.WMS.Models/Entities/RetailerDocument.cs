using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class RetailerDocument
{
    public Guid RetailerId { get; set; }

    public Guid DocumentId { get; set; }

    public Guid ReferenceNo { get; set; }

    public virtual Document Document { get; set; } = null!;

    public virtual Retailer Retailer { get; set; } = null!;
}
