
using BuildingBlocks.Domain.Entities;
using static Azure.Core.HttpHeader;

namespace OMS.WMS.Mobile.Domain.Models;
public class GetDevicesFilter
{
    public Guid? Id { get; set; }
    public Guid? WarehouseId { get; set; }
    public Guid? PersonId { get; set; }
    public int[] DeviceStatusId { get; set; } = new int[0] { };
    public string DeviceName { get; set; } = "";
    public string SerialNo { get; set; } = "";
    public string IMEI_1 { get; set; }= "";
    public string IMEI_2 { get; set; }= "";
    public string PersonName { get; set; } = "";
    public string WarehouseName { get; set; } = "";

    public string Brand { get; set; } = "";

    public string PersonFirstName { get; set; } = "";

    public string PersonSurname { get; set; } = "";

    public bool MustApplyFilter()
        => Id.HasValue && (Id.Value != Guid.Empty) ||
            WarehouseId.HasValue && (WarehouseId.Value != Guid.Empty) ||
            PersonId.HasValue && (PersonId.Value != Guid.Empty) ||
            (DeviceStatusId != null && DeviceStatusId.Length >= 1 && this.DeviceStatusId.All(e => e != 0)) ||
            !string.IsNullOrEmpty(PersonName) ||
            !string.IsNullOrEmpty(WarehouseName) ||
            !string.IsNullOrEmpty(DeviceName) ||
            !string.IsNullOrEmpty(SerialNo) ||
            !string.IsNullOrEmpty(IMEI_1) ||
            !string.IsNullOrEmpty(IMEI_2) ||
            !string.IsNullOrEmpty(Brand) ||
            !string.IsNullOrEmpty(PersonFirstName) ||
            !string.IsNullOrEmpty(PersonSurname);
}
