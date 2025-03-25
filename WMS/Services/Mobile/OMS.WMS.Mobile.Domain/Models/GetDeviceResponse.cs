using BuildingBlocks.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Mobile.Domain.Models
{
    public class GetDeviceResponse
    {
        public Guid Id { get; set; }
        public Guid PersonId { get; set; }
        public Guid? WarehouseId { get; set; } = null!;
        public int DeviceStatusId { get; set; }
        public string SerialNo { get; set; } = null!;
        public string Brand { get; set; } = null!;
        public string DeviceName { get; set; } = null!;
        public string DeviceType { get; set; } = null!;
        public string YearClass { get; set; } = null!;
        public string Manufacturer { get; set; } = null!;
        public string ModelName { get; set; } = null!;
        public string BuildId { get; set; } = null!;
        public string OSName { get; set; } = null!;
        public string OSVersion { get; set; } = null!;
        public string IMEI_1 { get; set; } = null!;
        public string IMEI_2 { get; set; } = null!;
        public string StatusDescription { get; set; } = "";
        public string DeviceId { get; set; } = "";

        public WarehouseDto? Warehouse { get; set; } = null!;

        public PersonDto? Person { get; set; } = null!;

        public DeviceStatusDto? DeviceStatus { get; set; }
    }
}
