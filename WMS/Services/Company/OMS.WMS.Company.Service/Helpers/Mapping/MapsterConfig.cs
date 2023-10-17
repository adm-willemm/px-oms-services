using BuildingBlocks.Domain.Enums;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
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
        TypeAdapterConfig<string, List<CourierDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<CourierDto>>(str));
        TypeAdapterConfig<string, CourierDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<CourierDto>(str));
        TypeAdapterConfig<string, CompanyContactPersonDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<CompanyContactPersonDto>(str));
        TypeAdapterConfig<string, CompanyDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<CompanyDto>(str));
        TypeAdapterConfig<string, List<CompanyTypeDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<CompanyTypeDto>> (str));
        TypeAdapterConfig<string, List<DesignationDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<DesignationDto>>(str));
        TypeAdapterConfig<string, List<GenderDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<GenderDto>>(str));
        TypeAdapterConfig<string, List<RouteDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<RouteDto>>(str));
        TypeAdapterConfig<string, List<TitleDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<TitleDto>>(str));
        TypeAdapterConfig<string, AddressDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<AddressDto>(str));
        TypeAdapterConfig<string, PersonDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<PersonDto>(str));
        TypeAdapterConfig<string, List<AddressTypeDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<AddressTypeDto>>(str));
        TypeAdapterConfig<string, List<AddressDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<AddressDto>>(str));
        TypeAdapterConfig<string, List<PersonDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<PersonDto>>(str));
        TypeAdapterConfig<string, List<ContactTypeDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<ContactTypeDto>>(str));
        TypeAdapterConfig<string, List<RegionDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<RegionDto>>(str));
        TypeAdapterConfig<string, List<RetailerNoteDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<RetailerNoteDto>>(str));
        TypeAdapterConfig<string, List<FinancialClassDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<FinancialClassDto>>(str));
        TypeAdapterConfig<string, List<PaymentMethodDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<PaymentMethodDto>>(str));
        TypeAdapterConfig<string, List<RetailerTypeDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<RetailerTypeDto>>(str));
        TypeAdapterConfig<string, List<StoreTypeDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<StoreTypeDto>>(str));
        TypeAdapterConfig<string, SupplierDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<SupplierDto>(str));
        TypeAdapterConfig<string, List<SupplierDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<SupplierDto>>(str));
        TypeAdapterConfig<string, RetailerProfileDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<RetailerProfileDto>(str));
        TypeAdapterConfig<string, List<RetailerProfileDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<RetailerProfileDto>>(str));
        TypeAdapterConfig<string, RetailerTellerDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<RetailerTellerDto>(str));
        TypeAdapterConfig<string, List<RetailerTellerDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<RetailerTellerDto>>(str));
        TypeAdapterConfig<string, RetailerTerminalDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<RetailerTerminalDto>(str));
        TypeAdapterConfig<string, List<RetailerTerminalDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<RetailerTerminalDto>>(str));
        //AddressDto
        TypeAdapterConfig.GlobalSettings.Default.IgnoreNullValues(true);
        TypeAdapterConfig.GlobalSettings.EnableJsonMapping();
        TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
    }

    private static CompanyTypeEnum DetermineCompanyContext(BuildingBlocks.Domain.Entities.Company company)
    {
        if (company.RetailerProfile.IsNotNull())
            return CompanyTypeEnum.Retailer;

        if (company.Supplier.IsNotNull())
            return CompanyTypeEnum.Supplier;

        if (company.Courier.IsNotNull())
            return CompanyTypeEnum.Courier;

        return CompanyTypeEnum.None;
    }
}