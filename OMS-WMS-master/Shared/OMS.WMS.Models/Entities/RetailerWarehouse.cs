using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class RetailerWarehouse
{
    public Guid WarehouseId { get; set; }

    public Guid RetailerId { get; set; }

    public bool IsActive { get; set; }

    public virtual Retailer Retailer { get; set; } = null!;

    public virtual Warehouse Warehouse { get; set; } = null!;
}
