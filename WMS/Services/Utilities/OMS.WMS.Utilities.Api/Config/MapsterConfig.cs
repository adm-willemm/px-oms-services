using OMS.WMS.Utilities.Service.Models;

namespace OMS.WMS.Utilities.Service.Config
{
    public static class MapsterConfig
    {
        public static void RegisterMapsterConfiguration(this IServiceCollection services)
        {
            TypeAdapterConfig<PersonAccessModifyRequest, PersonAccessRequestJsonModel>.NewConfig()
                    .Map(dest => dest.Type, src => src.Type)
                    .Map(dest => dest.ActionId, src => src.ActionId)
                    .Map(dest => dest.PersonId, src => src.PersonId)
                    .Map(dest => dest.AccessList, src => src.AccessList);
        }
    }
}
