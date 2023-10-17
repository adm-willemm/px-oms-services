using BuildingBlocks.Domain.Models;
using Mapster;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System.Reflection;

namespace OMS.WMS.Company.Service.Helpers.Mapping;

public static class MapsterConfig
{
    public static void AddMapster(this IServiceCollection services)
    {
        TypeAdapterConfig<string, List<CompanyDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<CompanyDto>>(str));
        TypeAdapterConfig<string, List<CompanyAddressDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<CompanyAddressDto>>(str));
        TypeAdapterConfig.GlobalSettings.Default.IgnoreNullValues(true);
        TypeAdapterConfig.GlobalSettings.EnableJsonMapping();
        TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
    }
}