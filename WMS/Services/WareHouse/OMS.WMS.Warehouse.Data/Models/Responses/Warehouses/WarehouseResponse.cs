using OMS.WMS.Warehouse.Data.Models.Responses.Regions;

namespace OMS.WMS.Warehouse.Data.Models.Responses.Warehouses;

public class WarehouseResponse
{
    public Guid WarehouseId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid RegionId { get; set; }
    public int WarehouseTypeId { get; set; }
    public Guid? ParentWarehouseId { get; set; }
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string GPSLocation { get; set; } = null!;
    public string? Notes { get; set; }
    public int SageEvoTypeId { get; set; }
    public bool CanReceivePR { get; set; }
    public bool CanReceive { get; set; }
    public bool CanDispatch { get; set; }
    public bool AllowBuyInto { get; set; }
    public bool AllowSellFrom { get; set; }
    public bool AllowNegativeStock { get; set; }
    public bool AllowBinLocations { get; set; }
    public int? mig_wh_id { get; set; }
    public WarehouseTypeResponse WarehouseTypeResponse { get; set; }
    public RegionResponse RegionResponse { get; set; }
}
