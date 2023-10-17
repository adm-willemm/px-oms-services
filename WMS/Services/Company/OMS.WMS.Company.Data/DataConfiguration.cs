using BuildingBlocks.Domain.Enums;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Company.Data.Requests.Address;
using OMS.WMS.Company.Data.Requests.Companies;
using OMS.WMS.Company.Data.Requests.Contact;
using OMS.WMS.Company.Data.Requests.Retailer;
using OMS.WMS.Company.Data.Requests.RetailerNotes;
using OMS.WMS.Company.Data.Responses.Companies;
using OMS.WMS.Company.Data.Responses.Courier;
using OMS.WMS.Company.Data.Responses.Retailers;
using OMS.WMS.Company.Data.Responses.Supplier;

namespace OMS.WMS.Company.Data;
using BuildingBlocks.Domain.Entities;
using OMS.WMS.Company.Data.Responses.CompanyAddresses;

public static class DataConfiguration
{

    #region Retailer
    public static RetailerProfile ToRetailerDb(this CreateRetailerProfileRequest request, Guid companyId)
    => new()
    {
        CompanyId = companyId,
        RetailerTypeId = request.RetailerTypeId,
        FinancialClassId = request.FinancialClassId,
        A3Frame = request.A3Frame,
        AFramePavementSigns = request.AFramePavementSigns,
        AgeComplianceSticker = request.AgeComplianceSticker,
        APPC = request.APPC,
        ApprovedBy = Guid.NewGuid().ToString().Substring(0, 6),
        B2BChannelId = request.B2BChannelId,
        BetslipHolder = request.BetslipHolder,
        CashingType = request.CashingType,
        CommissionClass = request.CommissionClass,
        ContractExpiryDate = request.ContractExpiryDate,
        DDRID = request.DDRID,
        DepositAmount = request.DepositAmount,
        DepositPaid = request.DepositPaid,
        EaziwinBetslipHolder1 = request.EaziwinBetslipHolder1,
        EaziwinBetslipHolder2 = request.EaziwinBetslipHolder2,
        EaziwinBetslipHolder3 = request.EaziwinBetslipHolder3,
        GidaniJackpotSign = request.GidaniJackpotSign,
        GidaniPlaystation = request.GidaniPlaystation,
        GidaniSidewalkFlag = request.GidaniSidewalkFlag,
        GidaniWallmountSign = request.GidaniWallmountSign,
        IsAutoCash = request.IsAutoCash,
        ITCRiskScore = request.ITCRiskScore,
        ITCRiskType = request.ITCRiskType,
        JackpotSignAndSleeve = request.JackpotSignAndSleeve,
        MagisterialDistrict = request.MagisterialDistrict,
        OnlinePriv = request.OnlinePriv,
        OnlineType = request.OnlineType,
        ParticipateCodeOfPract = request.ParticipateCodeOfPract,
        PavementFlags = request.PavementFlags,
        PavementFlagsBase = request.PavementFlagsBase,
        PaymentTypeId = request.PaymentTypeId,
        PlayStationG1 = request.PlayStationG1,
        PlayStationG2 = request.PlayStationG2,
        RetailerStatusId = 1,
        RetailerId = request.RetailerId,
        RetailerManual = 1,
        RouteNumber = request.RouteNumber,
        SalesClass = request.SalesClass,
        StoreTypeId = request.StoreTypeId,
        StoreType = request.StoreType,
        TelescopicFlags = request.TelescopicFlags,
        WallMount = request.WallMount
    };

    public static RetailerTellerDto ToRetailerTellerDto(this CreateTellerRequest request, Guid companyId)
    => new()
    {
        DefaultLangCode = request.DefaultLangCode,
        FinancialClass = request.FinancialClass,
        TellerType = request.TellerType,
        TellerNumber = request.TellerNumber,
        TemplateName = request.TemplateName,
        CompanyId = companyId,
        IsSST = request.IsSST
    };

    public static RetailerTerminal ToRetailerTerminalDto(this CreateTerminalRequest request)

    => new()
    {
        TemplateName = request.TemplateName,
        TerminalNumber = request.TerminalNumber,
        FinancialClass = request.FinancialClass,
        CommisionClass = request.CommisionClass,
        ActivationDate = request.ActivationDate,
        TerminalTypeId = request.TerminalTypeId,
        CompanyId = request.RetailerId,
        RetailerTellerId = request.RetailerTellerId
    };

    public static RetailerProfileResponse ToRetailerResponse(this RetailerProfile retailerProfile)
    {
        var response = new RetailerProfileResponse();
        if (retailerProfile.IsNull())
            return null;

        response.A3Frame = retailerProfile.A3Frame;
        response.AFramePavementSigns = retailerProfile.AFramePavementSigns;
        response.AgeComplianceSticker = retailerProfile.AgeComplianceSticker;
        response.APPC = retailerProfile.APPC;
        response.ApprovedBy = retailerProfile.ApprovedBy;
        response.B2BChannelId = retailerProfile?.B2BChannelId;
        response.SalesClass = retailerProfile?.SalesClass;
        response.BetslipHolder = retailerProfile?.BetslipHolder;
        response.CashingType = retailerProfile?.CashingType;
        response.CommissionClass = retailerProfile?.CommissionClass;
        response.CompanyId = retailerProfile.CompanyId;
        response.ContractExpiryDate = retailerProfile?.ContractExpiryDate;
        response.DDRID = retailerProfile?.DDRID;
        response.RouteNumber = retailerProfile.RouteNumber;
        response.ITCRiskType = retailerProfile?.ITCRiskType;
        response.ITCRiskScore = retailerProfile.ITCRiskScore;
        response.GidaniSidewalkFlag = retailerProfile.GidaniSidewalkFlag;
        response.GidaniJackpotSign = retailerProfile.GidaniJackpotSign;
        response.GidaniPlaystation = retailerProfile?.GidaniPlaystation;
        response.GidaniWallmountSign = retailerProfile.GidaniWallmountSign;
        response.IsAutoCash = retailerProfile.IsAutoCash;
        response.RetailerId = retailerProfile?.RetailerId;
        response.DepositAmount = retailerProfile?.DepositAmount;
        response.DepositPaid = retailerProfile?.DepositPaid;
        response.OnlinePriv = retailerProfile?.OnlinePriv;
        response.OnlineType = retailerProfile?.OnlineType;
        response.PlayStationG1 = retailerProfile?.PlayStationG1;
        response.PlayStationG2 = retailerProfile?.PlayStationG2;
        response.EaziwinBetslipHolder1 = retailerProfile.EaziwinBetslipHolder1;
        response.EaziwinBetslipHolder2 = retailerProfile.EaziwinBetslipHolder2;
        response.EaziwinBetslipHolder3 = retailerProfile.EaziwinBetslipHolder3;
        response.MagisterialDistrict = retailerProfile.MagisterialDistrict;
        response.PavementFlags = retailerProfile?.PavementFlags;
        response.PavementFlagsBase = retailerProfile?.PavementFlagsBase;
        response.TelescopicFlags = retailerProfile?.TelescopicFlags;
        response.WallMount = retailerProfile?.WallMount;
        response.JackpotSignAndSleeve = retailerProfile?.JackpotSignAndSleeve;
        return response;
    }

    public static IEnumerable<RetailerProfileResponse> ToRetailerListResponse(this IEnumerable<RetailerProfile> retailerProfiles)
    {
        var result = new List<RetailerProfileResponse>();
        if (retailerProfiles?.Count() < 1)
            return result;

        result.AddRange(retailerProfiles.Select(retailerProfile => new RetailerProfileResponse()
        {
            A3Frame = retailerProfile.A3Frame,
            AFramePavementSigns = retailerProfile.AFramePavementSigns,
            AgeComplianceSticker = retailerProfile.AgeComplianceSticker,
            APPC = retailerProfile.APPC,
            ApprovedBy = retailerProfile.ApprovedBy,
            B2BChannelId = retailerProfile?.B2BChannelId,
            SalesClass = retailerProfile?.SalesClass,
            BetslipHolder = retailerProfile?.BetslipHolder,
            CashingType = retailerProfile?.CashingType,
            CommissionClass = retailerProfile?.CommissionClass,
            CompanyId = retailerProfile.CompanyId,
            ContractExpiryDate = retailerProfile?.ContractExpiryDate,
            DDRID = retailerProfile?.DDRID,
            RouteNumber = retailerProfile.RouteNumber,
            ITCRiskType = retailerProfile?.ITCRiskType,
            ITCRiskScore = retailerProfile.ITCRiskScore,
            GidaniSidewalkFlag = retailerProfile.GidaniSidewalkFlag,
            GidaniJackpotSign = retailerProfile.GidaniJackpotSign,
            GidaniPlaystation = retailerProfile?.GidaniPlaystation,
            GidaniWallmountSign = retailerProfile.GidaniWallmountSign,
            IsAutoCash = retailerProfile.IsAutoCash,
            RetailerId = retailerProfile?.RetailerId,
            DepositAmount = retailerProfile?.DepositAmount,
            DepositPaid = retailerProfile?.DepositPaid,
            OnlinePriv = retailerProfile?.OnlinePriv,
            OnlineType = retailerProfile?.OnlineType,
            PlayStationG1 = retailerProfile?.PlayStationG1,
            PlayStationG2 = retailerProfile?.PlayStationG2,
            EaziwinBetslipHolder1 = retailerProfile.EaziwinBetslipHolder1,
            EaziwinBetslipHolder2 = retailerProfile.EaziwinBetslipHolder2,
            EaziwinBetslipHolder3 = retailerProfile.EaziwinBetslipHolder3,
            MagisterialDistrict = retailerProfile.MagisterialDistrict,
            PavementFlags = retailerProfile?.PavementFlags,
            PavementFlagsBase = retailerProfile?.PavementFlagsBase,
            TelescopicFlags = retailerProfile?.TelescopicFlags,
            WallMount = retailerProfile?.WallMount,
            JackpotSignAndSleeve = retailerProfile?.JackpotSignAndSleeve
        }));
        return result;
    }

    public static RetailerTerminalResponse ToRetailerTerminalResponse(this RetailerTerminal retailerTerminal)
    => new()
    {
        ActivationDate = retailerTerminal?.ActivationDate,
        CommisionClass = retailerTerminal?.CommisionClass,
        CompanyId = retailerTerminal.CompanyId,
        FinancialClass = retailerTerminal?.FinancialClass,
        Id = retailerTerminal.Id,
        RetailerTellerId = retailerTerminal?.RetailerTellerId,
        TemplateName = retailerTerminal?.TemplateName,
        TerminalNumber = retailerTerminal?.TerminalNumber,
        TerminalTypeId = retailerTerminal.TerminalTypeId
    };

    public static IEnumerable<RetailerTerminalResponse> ToRetailerTerminalListResponse(this IEnumerable<RetailerTerminal> retailerTerminals)
    {
        var result = new List<RetailerTerminalResponse>();
        if (retailerTerminals?.Count() < 1)
            return result;

        result.AddRange(retailerTerminals.Select(retailerTerminal => new RetailerTerminalResponse()
        {
            ActivationDate = retailerTerminal.ActivationDate,
            CompanyId = retailerTerminal.CompanyId,
            Id = retailerTerminal.Id,
            RetailerTellerId = retailerTerminal.RetailerTellerId,
            TemplateName = retailerTerminal.TemplateName,
            TerminalNumber = retailerTerminal.TerminalNumber,
            TerminalTypeId = retailerTerminal.TerminalTypeId,
            CommisionClass = retailerTerminal.CommisionClass,
            FinancialClass = retailerTerminal.FinancialClass
        }));
        return result;
    }
    #endregion

    #region Company
    public static Company ToCompanyDto(this CreateCompanyRequest request)
    => new()
    {
        BBBEEAffidavit = request.BBBEEAffidavit,
        BBBEECertificate = request.BBBEECertificate,
        BusinessCategory = request.BusinessCategory,
        CKRegNo = request.CKRegNo,
        Code = request.Code,
        RefCompanyId = request.RefCompanyId,
        CompanyTypeId = request.CompanyTypeId,
        EvoClientId = request.EvoClientId,
        EvoIntegrated = request.EvoIntegrated,
        IsExported = request.IsExported,
        IsVatRegistered = request.IsVatRegistered,
        LibraryDir = request.LibraryDir,
        MerchantId = request.MerchantId,
        RegionId = request.RegionId,
        CompanyName = request.CompanyName,
        SequenceNumber = request.SequenceNumber,
        TaxName = request.TaxName,
        TradingAs = request.TradingAs,
        VatRegNumber = request.VatRegNumber,
        RouteId = request.RouteId,
        IsActive = true,
        IsDeleted = false,
        BBBEECertificateDate = request.BBBEECertificateDate,
        BBBEECertificateExpiryDate = request.BBBEECertificateExpiryDate,
        BBBEEAffidavitDate = request.BBBEEAffidavitDate,
        BBBEEAffidavitExpiryDate = request.BBBEEAffidavitExpiryDate

    };

    public static Company ToCompanyDto(this CreateCompanyBranchRequest request)
    => new()
    {
        BBBEEAffidavit = request.BBBEEAffidavit,
        BBBEECertificate = request.BBBEECertificate,
        BusinessCategory = request.BusinessCategory,
        CKRegNo = request.CKRegNo,
        Code = request.Code,
        CompanyTypeId = request.CompanyTypeId,
        EvoClientId = request.EvoClientId,
        EvoIntegrated = request.EvoIntegrated,
        IsExported = request.IsExported,
        IsVatRegistered = request.IsVatRegistered,
        LibraryDir = request.LibraryDir,
        MerchantId = request.MerchantId,
        RegionId = request.RegionId,
        CompanyName = request.CompanyName,
        SequenceNumber = request.SequenceNumber,
        TaxName = request.TaxName,
        TradingAs = request.TradingAs,
        VatRegNumber = request.VatRegNumber,
        BillToParentCompanyId = request.ParentCompanyId,
        ParentCompanyId = request.ParentCompanyId,
        RefCompanyId = request.RefCompanyId,
        HeadOfficeCompId = request.HeadOfficeCompId,
        RouteId = request.RouteId,
        IsActive = true,
        IsDeleted = false,
        BBBEECertificateDate = request.BBBEECertificateDate,
        BBBEECertificateExpiryDate = request.BBBEECertificateExpiryDate,
        BBBEEAffidavitDate = request.BBBEEAffidavitDate,
        BBBEEAffidavitExpiryDate = request.BBBEEAffidavitExpiryDate
    };

    public static List<CompanyProfileResponse> ToCompanyListResponse(this List<Company> companies)   
    {
        var result = new List<CompanyProfileResponse>();
        if (companies?.Count < 1)
            return result;
        
        result.AddRange(companies.Select(companyResponse => new CompanyProfileResponse()
        {
            BBBEEAffidavit = companyResponse.BBBEEAffidavit,
            BBBEECertificate = companyResponse.BBBEECertificate,
            BillToParentCompanyId = companyResponse.BillToParentCompanyId,
            BusinessCategory = companyResponse.BusinessCategory,
            CKRegNo = companyResponse.CKRegNo,
            Code = companyResponse.Code,
            CompanyTypeId = companyResponse.CompanyTypeId,
            EvoClientId = companyResponse.EvoClientId,
            EvoIntegrated = companyResponse.EvoIntegrated,
            HeadOfficeCompId = companyResponse.HeadOfficeCompId,
            IsExported = companyResponse.IsExported,
            IsVatRegistered = companyResponse.IsVatRegistered,
            LibraryDir = companyResponse.LibraryDir,
            MerchantId = companyResponse.MerchantId,
            ParentCompanyId = companyResponse.ParentCompanyId,
            RefCompanyId = companyResponse.RefCompanyId,
            RegionId = companyResponse.RegionId,
            SequenceNumber = companyResponse.SequenceNumber,
            TaxName = companyResponse.TaxName,
            TradingAs = companyResponse.TradingAs,
            VatRegNumber = companyResponse.VatRegNumber,
            CompanyContext = companyResponse.DetermineCompanyContext(),
            RetailerProfile = companyResponse?.RetailerProfile.ToRetailerResponse(),
            Supplier = companyResponse?.Supplier.ToSupplierResponse(),
            Courier = companyResponse?.Courier.ToCourierResponse(),
            CompanyId = companyResponse.Id,
            IsActive = companyResponse.IsActive
        }));
        return result;
    }

    public static CompanyTypeEnum DetermineCompanyContext(this Company company)
    {
        if (company.RetailerProfile.IsNotNull())
            return CompanyTypeEnum.Retailer;

        if (company.Supplier.IsNotNull())
            return CompanyTypeEnum.Supplier;

        if (company.Courier.IsNotNull())
            return CompanyTypeEnum.Courier;

        return CompanyTypeEnum.None;
    }

    public static CompanyProfileResponse ToCompanyResponse(this Company company)    
    {
        CompanyProfileResponse response = null;
        if (company.IsNull())
            return response;

        response = new CompanyProfileResponse
        {
            BBBEEAffidavit = company.BBBEEAffidavit,
            BBBEECertificate = company.BBBEECertificate,
            BillToParentCompanyId = company.BillToParentCompanyId,
            BusinessCategory = company.BusinessCategory,
            CKRegNo = company.CKRegNo,
            Code = company.Code,
            CompanyTypeId = company.CompanyTypeId,
            EvoClientId = company.EvoClientId,
            EvoIntegrated = company.EvoIntegrated,
            HeadOfficeCompId = company.HeadOfficeCompId,
            IsExported = company.IsExported,
            IsVatRegistered = company.IsVatRegistered,
            LibraryDir = company.LibraryDir,
            MerchantId = company.MerchantId,
            ParentCompanyId = company.ParentCompanyId,
            RefCompanyId = company.RefCompanyId,
            RegionId = company.RegionId,
            SequenceNumber = company.SequenceNumber,
            TaxName = company.TaxName,
            TradingAs = company.TradingAs,
            VatRegNumber = company.VatRegNumber,
            CompanyContext = company.DetermineCompanyContext(),
            RetailerProfile = company?.RetailerProfile.ToRetailerResponse(),
            Supplier = company?.Supplier.ToSupplierResponse(),
            Courier = company?.Courier.ToCourierResponse(),
            CompanyId = company.Id,
            IsActive = company.IsActive
        };
        return response;
    }

    #endregion

    #region Address

    public static CompanyAddressDto ToCompanyAddressDto(this CreateCompanyAddressRequest createCompanyAddressRequest, Guid companyId)
    => new()
    {
        AddressId = createCompanyAddressRequest.AddressId,
        AddressTypeId = createCompanyAddressRequest.AddressTypeId,
        IsPrimary = createCompanyAddressRequest.IsPrimary,
        CompanyId = companyId
    };

    public static Address ToAddress(this CreateAddressRequest createAddressRequest)
    => new()
    {           
        City = createAddressRequest.City,
        GPSCoOrdinates = createAddressRequest?.GPSCoOrdinates,
        Line1 = createAddressRequest.Line1,
        Line2 = createAddressRequest.Line2,
        Line3 = createAddressRequest.Line3,
        Line4 = createAddressRequest.Line4,
        PostalCode = createAddressRequest.PostalCode,
        RegionId = createAddressRequest.RegionId
    };

    private static CompanyAddressesResponse ToAddressResponse(this CompanyAddress companyAddress)
        => new()
        {

        };
    #endregion

    #region Person
    public static Person ToPerson(this CreatePersonRequest createPersonRequest, Guid companyId)
    => new()
    {
        CompanyId = companyId,
        Department = createPersonRequest.Department,
        DesignationId = createPersonRequest.DesignationId,
        DOB = createPersonRequest.DOB,
        EmployeeNumber = createPersonRequest.EmployeeNumber,
        FirstName = createPersonRequest.FirstName,
        GenderId = createPersonRequest.GenderId,
        IDNumber = createPersonRequest.IDNumber,
        OtherName = createPersonRequest.OtherName,
        PassportNumber = createPersonRequest.PassportNumber,
        Surname = createPersonRequest.Surname,
        TitleId = createPersonRequest.TitleId,
    };

    public static CompanyContactPerson ToCompanyContactPersonDto(this CreateCompanyContactPersonRequest createCompanyContactPersonRequest, Guid companyId)
    => new()
    {
        CompanyId = companyId,
        ContactTypeId = createCompanyContactPersonRequest.ContactTypeId,
        PersonId = createCompanyContactPersonRequest.PersonId,
        IsPrimary = createCompanyContactPersonRequest.IsPrimary
    };

    #endregion

    #region RetailerNotes
    public static RetailerNote ToRetailerNotesDb(this CreateRetailerNoteRequest request)
    => new()
    {
        RetailerId = request.RetailerId,
        Description = request.Description,
    };

    #endregion

    #region Supplier
    public static SupplierResponse ToSupplierResponse(this Supplier supplier)
    {
        var response = new SupplierResponse();
        if (supplier.IsNull())
            return null;
        
        response.Code = supplier.Code;
        response.Description = supplier.Description;
        response.CompanyId = supplier.CompanyId;
        return response;
    }

    public static IEnumerable<SupplierResponse> ToSupplierListResponse(this IEnumerable<Supplier> suppliers)
    {
        var result = new List<SupplierResponse>();
        if (suppliers?.Count() < 1)
            return result;

        result.AddRange(suppliers.Select(supplier => new SupplierResponse()
        {
            Code = supplier.Code,
            Description = supplier.Description,
            CompanyId = supplier.CompanyId,
            
        }));
        return result;
    }

    #endregion


            #region Courier
    public static CourierResponse ToCourierResponse(this Courier courier)    
    {
        var response = new CourierResponse();
        if (courier.IsNull())
            return null;

        response.HasSLA = courier.HasSLA;
        response.CompanyId = courier.CompanyId;
        return response;
    }

    #endregion
}