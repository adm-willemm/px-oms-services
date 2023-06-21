using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class CourierWarehouse
{
    public Guid WarehouseId { get; set; }

    public Guid CourierId { get; set; }

    public Guid CourierDriverId { get; set; }

    public virtual Courier Courier { get; set; } = null!;

    public virtual CourierDriver CourierDriver { get; set; } = null!;

    public virtual Warehouse Warehouse { get; set; } = null!;
}
