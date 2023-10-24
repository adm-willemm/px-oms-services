using BuildingBlocks.Domain.Enums;
using BuildingBlocks.Domain.Models;
using System.Reflection;

namespace OMS.WMS.UserProfile.Api.Mapping
{
    public static class MapsterConfig
    {
        public static void RegisterMapsterConfiguration(this IServiceCollection services)
        {
            TypeAdapterConfig<DeviceUserDto, DeviceUser>
                .NewConfig()
                .Map(dest => dest.DeviceStatusId, src => DeviceStatusEnum.ACTIVE);

            TypeAdapterConfig.GlobalSettings.Default.IgnoreNullValues(true);
            TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
        }
    }
}
