using BuildingBlocks.Domain.Entities;
using OMS.WMS.Warehouse.Data.Requests.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Warehouse.Data;

public static class DeviceExtensions
{
    public static Device ToDeviceDb(this CreateDeviceRequest request, Guid companyId)
    => new()
    {
        CompanyId = companyId,
        IMEI_1 = request.IMEI_1,
        IMEI_2 = request.IMEI_2,
        DeviceStatusId = request.DeviceTypeId,
        DeviceTypeId = request.DeviceTypeId,
        IsActive = true,
        IsDeleted = false,
        Make = request.Make,
        Model = request.Model,
        PlatformVersion = request.PlatformVersion,
        SerialNo = request.SerialNo
    };
}