using BuildingBlocks.Domain.Entities.WareHouseEntities;
using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class MobileWarehouse
{
    public Guid WarehouseId { get; set; }

    public Guid PersonId { get; set; }

    public int VehicelTypeId { get; set; }

    public string MakeModel { get; set; } = null!;

    public string RegistrationNo { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;

    public virtual VehicleType VehicelType { get; set; } = null!;

    public virtual WareHouse Warehouse { get; set; } = null!;
}
