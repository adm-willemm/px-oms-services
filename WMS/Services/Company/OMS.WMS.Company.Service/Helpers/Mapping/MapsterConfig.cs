using BuildingBlocks.Domain.Enums;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System.Reflection;

namespace OMS.WMS.Company.Service.Helpers.Mapping;

using BuildingBlocks.Domain.Entities;
using OMS.WMS.Company.Data.Requests.Address;
using OMS.WMS.Company.Data.Requests.Companies;
using OMS.WMS.Company.Data.Requests.Contact;
using OMS.WMS.Company.Data.Requests.Retailer;
using OMS.WMS.Company.Data.Requests.RetailerNotes;

public static class MapsterConfig
{
    public static void AddMapster(this IServiceCollection services)
    { 
        TypeAdapterConfig<string, List<TerminalTypeDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<TerminalTypeDto>>(str));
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
        TypeAdapterConfig<CreateCompanyRequest, Company>
                .NewConfig()
                .Map(dest => dest.BBBEEAffidavit, src => src.BBBEEAffidavit)
                .Map(dest => dest.BBBEECertificate, src => src.BBBEECertificate)
                .Map(dest => dest.BusinessCategory, src => src.BusinessCategory)
                .Map(dest => dest.CKRegNo, src => src.CKRegNo)
                .Map(dest => dest.Code, src => src.Code)
                .Map(dest => dest.RefCompanyId, src => src.RefCompanyId)
                .Map(dest => dest.CompanyTypeId, src => src.CompanyTypeId)
                .Map(dest => dest.EvoClientId, src => src.EvoClientId)
                .Map(dest => dest.EvoIntegrated, src => src.EvoIntegrated)
                .Map(dest => dest.IsVatRegistered, src => src.IsVatRegistered)
                .Map(dest => dest.LibraryDir, src => src.LibraryDir)
                .Map(dest => dest.MerchantId, src => src.MerchantId)
                .Map(dest => dest.RegionId, src => src.RegionId)
                .Map(dest => dest.CompanyName, src => src.CompanyName)
                .Map(dest => dest.SequenceNumber, src => src.SequenceNumber)
                .Map(dest => dest.TaxName, src => src.TaxName)
                .Map(dest => dest.TradingAs, src => src.TradingAs)
                .Map(dest => dest.VatRegNumber, src => src.VatRegNumber)
                .Map(dest => dest.IsActive, src => src.IsActive)
                .Map(dest => dest.IsDeleted, src => src.IsDeleted)
                .Map(dest => dest.RouteId, src => src.RouteId)
                .Map(dest => dest.BBBEECertificateDate, src => src.BBBEECertificateDate)
                .Map(dest => dest.BBBEECertificateExpiryDate, src => src.BBBEECertificateExpiryDate)
                .Map(dest => dest.BBBEEAffidavitDate, src => src.BBBEEAffidavitDate)
                .Map(dest => dest.BBBEEAffidavitExpiryDate, src => src.BBBEEAffidavitExpiryDate);
        TypeAdapterConfig<CreateCompanyBranchRequest, Company>
                .NewConfig()
                .Map(dest => dest.BBBEEAffidavit, src => src.BBBEEAffidavit)
                .Map(dest => dest.BBBEECertificate, src => src.BBBEECertificate)
                .Map(dest => dest.BusinessCategory, src => src.BusinessCategory)
                .Map(dest => dest.CKRegNo, src => src.CKRegNo)
                .Map(dest => dest.Code, src => src.Code)
                .Map(dest => dest.RefCompanyId, src => src.RefCompanyId)
                .Map(dest => dest.CompanyTypeId, src => src.CompanyTypeId)
                .Map(dest => dest.EvoClientId, src => src.EvoClientId)
                .Map(dest => dest.EvoIntegrated, src => src.EvoIntegrated)
                .Map(dest => dest.IsVatRegistered, src => src.IsVatRegistered)
                .Map(dest => dest.LibraryDir, src => src.LibraryDir)
                .Map(dest => dest.MerchantId, src => src.MerchantId)
                .Map(dest => dest.RegionId, src => src.RegionId)
                .Map(dest => dest.CompanyName, src => src.CompanyName)
                .Map(dest => dest.SequenceNumber, src => src.SequenceNumber)
                .Map(dest => dest.TaxName, src => src.TaxName)
                .Map(dest => dest.TradingAs, src => src.TradingAs)
                .Map(dest => dest.VatRegNumber, src => src.VatRegNumber)
                .Map(dest => dest.BillToParentCompanyId, src => src.ParentCompanyId)
                .Map(dest => dest.ParentCompanyId, src => src.ParentCompanyId)
                .Map(dest => dest.HeadOfficeCompId, src => src.ParentCompanyId)
                .Map(dest => dest.IsActive, src => src.IsActive)
                .Map(dest => dest.IsDeleted, src => src.IsDeleted)
                .Map(dest => dest.RouteId, src => src.RouteId)  
                .Map(dest => dest.BBBEECertificateDate, src => src.BBBEECertificateDate)
                .Map(dest => dest.BBBEECertificateExpiryDate, src => src.BBBEECertificateExpiryDate)
                .Map(dest => dest.BBBEEAffidavitDate, src => src.BBBEEAffidavitDate)
                .Map(dest => dest.BBBEEAffidavitExpiryDate, src => src.BBBEEAffidavitExpiryDate);
        TypeAdapterConfig<CreateRetailerProfileRequest, RetailerProfile>
                .NewConfig()
                .Map(dest => dest.CompanyId, src => src.CompanyId)
                .Map(dest => dest.RetailerTypeId, src => src.RetailerTypeId)
                .Map(dest => dest.FinancialClassId, src => src.FinancialClassId)
                .Map(dest => dest.ApprovedBy, src => src.ApprovedBy)
                .Map(dest => dest.Code, src => src.Code)
                .Map(dest => dest.CashingType, src => src.CashingType)
                .Map(dest => dest.CommissionClass, src => src.CommissionClass)
                .Map(dest => dest.DepositAmount, src => src.DepositAmount)
                .Map(dest => dest.IsAutoCash, src => src.IsAutoCash)
                .Map(dest => dest.ITCRiskScore, src => src.ITCRiskScore)
                .Map(dest => dest.ITCRiskType, src => src.ITCRiskType)
                .Map(dest => dest.MagisterialDistrict, src => src.MagisterialDistrict)
                .Map(dest => dest.OnlinePriv, src => src.OnlinePriv)
                .Map(dest => dest.OnlineType, src => src.OnlineType)
                .Map(dest => dest.RetailerStatusId, src => src.RetailerStatusId)
                .Map(dest => dest.RetailerId, src => src.RetailerId)
                .Map(dest => dest.StoreTypeId, src => src.StoreTypeId)
                .Map(dest => dest.StoreType, src => src.StoreType)
                .Map(dest => dest.IsActive, src => src.IsActive)
                .Map(dest => dest.IsDeleted, src => src.IsDeleted);
        TypeAdapterConfig<CreateTellerRequest, RetailerTeller>
                .NewConfig()
                .Map(dest => dest.DefaultLangCode, src => src.DefaultLangCode)
                .Map(dest => dest.FinancialClass, src => src.FinancialClass)
                .Map(dest => dest.TellerType, src => src.TellerType)
                .Map(dest => dest.TellerNumber, src => src.TellerNumber)
                .Map(dest => dest.TemplateName, src => src.TemplateName)
                .Map(dest => dest.CompanyId, src => src.RetailerId)
                .Map(dest => dest.IsSST, src => src.IsSST)
                .Map(dest => dest.IsActive, src => src.IsActive)
                .Map(dest => dest.IsDeleted, src => src.IsDeleted);
        TypeAdapterConfig<CreateTerminalRequest, RetailerTerminal>
                .NewConfig()
                .Map(dest => dest.TemplateName, src => src.TemplateName)
                .Map(dest => dest.TerminalNumber, src => src.TerminalNumber)
                .Map(dest => dest.FinancialClass, src => src.FinancialClass)
                .Map(dest => dest.CommisionClass, src => src.CommisionClass)
                .Map(dest => dest.ActivationDate, src => src.ActivationDate)
                .Map(dest => dest.TerminalTypeId, src => src.TerminalTypeId)
                .Map(dest => dest.CompanyId, src => src.RetailerId)
                .Map(dest => dest.RetailerTellerId, src => src.RetailerTellerId)
                .Map(dest => dest.IsActive, src => src.IsActive)
                .Map(dest => dest.IsDeleted, src => src.IsDeleted);
        TypeAdapterConfig<CreateRetailerNoteRequest, RetailerNote>
                .NewConfig()
                .Map(dest => dest.RetailerId, src => src.RetailerId)
                .Map(dest => dest.Description, src => src.Description)
                .Map(dest => dest.IsActive, src => src.IsActive)
                .Map(dest => dest.IsDeleted, src => src.IsDeleted);
        TypeAdapterConfig<CreateAddressRequest, Address>
                .NewConfig()
                .Map(dest => dest.City, src => src.City)
                .Map(dest => dest.GPSCoOrdinates, src => src.GPSCoOrdinates)
                .Map(dest => dest.Line1, src => src.Line1)
                .Map(dest => dest.Line2, src => src.Line2)
                .Map(dest => dest.Line3, src => src.Line3)
                .Map(dest => dest.Line4, src => src.Line4)
                .Map(dest => dest.PostalCode, src => src.PostalCode)
                .Map(dest => dest.RegionId, src => src.RegionId)
                .Map(dest => dest.IsActive, src => src.IsActive)
                .Map(dest => dest.IsDeleted, src => src.IsDeleted);
        TypeAdapterConfig<CreateCompanyAddressRequest, CompanyAddress>
                .NewConfig()
                .Map(dest => dest.AddressId, src => src.AddressId)
                .Map(dest => dest.AddressTypeId, src => src.AddressTypeId)
                .Map(dest => dest.IsPrimary, src => src.IsPrimary)
                .Map(dest => dest.CompanyId, src => src.CompanyId);
        TypeAdapterConfig<CreatePersonRequest, Person>
                .NewConfig()
                .Map(dest => dest.CompanyId, src => src.CompanyId)
                .Map(dest => dest.Department, src => src.Department)
                .Map(dest => dest.DesignationId, src => src.DesignationId)
                .Map(dest => dest.DOB, src => src.DOB)
                .Map(dest => dest.EmployeeNumber, src => src.EmployeeNumber)
                .Map(dest => dest.FirstName, src => src.FirstName)
                .Map(dest => dest.GenderId, src => src.GenderId)
                .Map(dest => dest.IDNumber, src => src.IDNumber)
                .Map(dest => dest.OtherName, src => src.OtherName)
                .Map(dest => dest.PassportNumber, src => src.PassportNumber)
                .Map(dest => dest.Surname, src => src.Surname)
                .Map(dest => dest.TitleId, src => src.TitleId);
        TypeAdapterConfig<CreateCompanyContactPersonRequest, CompanyContactPerson>
                .NewConfig()
                .Map(dest => dest.CompanyId, src => src.CompanyId)
                .Map(dest => dest.ContactTypeId, src => src.ContactTypeId)
                .Map(dest => dest.PersonId, src => src.PersonId)
                .Map(dest => dest.IsPrimary, src => src.IsPrimary);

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