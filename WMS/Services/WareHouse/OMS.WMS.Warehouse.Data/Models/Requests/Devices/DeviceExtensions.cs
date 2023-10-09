using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Warehouse.Data.Models.Requests.Devices;

public static class DeviceExtensions
{
    public static Device ToDeviceDb(this CreateDeviceRequest request, Guid companyId)
    => new()
    {
        CompanyId = companyId,
        IMEI_1 = request.IMEI_1,
        IMEI_2 = request.IMEI_2,
        DeviceStatusId = (int)DeviceStatusEnum.ACTIVE,
        DeviceTypeId = (int)request.DeviceTypeId,
        IsActive = true,
        IsDeleted = false,
        Make = request.Make,
        Model = request.Model,
        PlatformVersion = request.PlatformVersion,
        SerialNo = request.SerialNo
    };
}