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
        TypeAdapterConfig<string, CompanyAddressDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<CompanyAddressDto>(str));
        TypeAdapterConfig<string, List<CompanyContactPersonDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<CompanyContactPersonDto>>(str));
        TypeAdapterConfig<string, CompanyContactPersonDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<CompanyContactPersonDto>(str));
        TypeAdapterConfig<string, CompanyDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<CompanyDto>(str));
        TypeAdapterConfig<string, List<CompanyTypeDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<CompanyTypeDto>> (str));
        TypeAdapterConfig<string, List<DesignationDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<DesignationDto>>(str));
        TypeAdapterConfig<string, List<GenderDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<GenderDto>>(str));
        TypeAdapterConfig<string, List<RouteDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<RouteDto>>(str));
        TypeAdapterConfig<string, List<TitleDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<TitleDto>>(str));
        TypeAdapterConfig<string, AddressDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<AddressDto>(str));
        TypeAdapterConfig<string, PersonDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<PersonDto>(str));
        //PersonDto
        TypeAdapterConfig.GlobalSettings.Default.IgnoreNullValues(true);
        TypeAdapterConfig.GlobalSettings.EnableJsonMapping();
        TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
    }
}