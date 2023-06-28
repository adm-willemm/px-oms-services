using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Entities.WareHouseEntities;
using BuildingBlocks.Domain.Models.Request.UtilitiesRequests.Barcode;

namespace BuildingBlocks.Domain.Models.Request.WareHouseRequests
{
    public class WarehouseBarcodeDto : BaseDtoType<WarehouseBarcodeDto, WarehouseBarcode>
    {
        public Guid WarehouseId { get; set; }
        public Guid BarcodeId { get; set; }
        public Guid ReferenceNo { get; set; }

        public BarcodeDto Barcode { get; set; } = null!;
        public WarehouseDto Warehouse { get; set; } = null!;
    }
}
