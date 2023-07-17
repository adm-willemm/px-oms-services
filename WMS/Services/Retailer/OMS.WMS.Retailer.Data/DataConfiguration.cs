using BuildingBlocks.Domain;
using OMS.WMS.Retailer.Data.Requests.Companies;
using OMS.WMS.Retailer.Data.Requests.Retailer;
using OMS.WMS.Retailer.Data.Responses.Companies;
using OMS.WMS.Retailer.Data.Responses.Retailers;
using OMS.WMS.Retailer.Data.Validators.Retailers;

namespace OMS.WMS.Retailer.Data;

public static class DataConfiguration
{
    public static RetailerProfileDto ToRetailerDto(this CreateRetailerProfileRequest request)
    => new()
    {
        CompanyId = request.CompanyId,
        RetailerTypeId = request.RetailerTypeId,
        FinancialClassId = request.FinancialClassId,
        A3Frame = request.A3Frame,
        AFramePavementSigns = request.AFramePavementSigns,
        AgeComplianceSticker = request.AgeComplianceSticker,
        APPC = request.APPC,
        ApprovedBy = request.ApprovedBy,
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
        RetailerId = request.RetailerId,
        RetailerManual = request.RetailerManual,
        RetailerStatusId = request.RetailerStatusId,
        RouteNumber = request.RouteNumber,
        SalesClass = request.SalesClass,
        StoreType = request.StoreType,
        StoreTypeId = request.StoreTypeId,
        TelescopicFlags = request.TelescopicFlags,
        WallMount = request.WallMount
    };

    public static CreateRetailerProfileResponse ToCreateRetailerResponse(this RetailerProfileDto retailerProfile)
    => new()
    {
           RetailerId = retailerProfile.RetailerId,
    };

    public static CreateCompanyResponse ToCreateCompanyResponse(this CompanyDto company)
    => new()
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
        RetailerName = company.RetailerName,
        SequenceNumber = company.SequenceNumber,
        TaxName = company.TaxName,
        TradingAs = company.TradingAs,
        VatRegNumber = company.VatRegNumber
    };


    public static List<RetailerTellerDto> ToRetailerTellerDto(this List<CreateTellerRequest> request, Guid retailerProfileId)
    {
        var response = new List<RetailerTellerDto>();
        response.AddRange(request.Select(tellerResponse => new RetailerTellerDto()
        {
              DefaultLangCode = tellerResponse.DefaultLangCode,
              FinancialClass = tellerResponse.FinancialClass,
              TellerType = tellerResponse.TellerType,
              TellerNumber = tellerResponse.TellerNumber,
              TemplateName = tellerResponse.TemplateName,
              RetailerId = retailerProfileId,
              IsSST = tellerResponse.IsSST
        }));

        return response;
    }

    public static List<RetailerTerminalDto> ToRetailerTerminalDto(this List<CreateTerminalRequest> request, Guid retailerProfileId)
    {
        var response = new List<RetailerTerminalDto>();
        response.AddRange(request.Select(tellerResponse => new RetailerTerminalDto()
        {
            TemplateName = tellerResponse.TemplateName,
            TerminalNumber = tellerResponse.TerminalNumber,
            FinancialClass = tellerResponse.FinancialClass,
            CommisionClass = tellerResponse.CommisionClass,
            ActivationDate = tellerResponse.ActivationDate,
            TerminalTypeId = tellerResponse.TerminalTypeId,
            InventoryId = tellerResponse.InventoryId,
            RetailerId = retailerProfileId,
            RetailerTellerId = tellerResponse.RetailerTellerId   
        }));

        return response;
    }

    public static List<RetailerNoteDto> ToRetailerNoteDto(this List<CreateRetailerNotesRequest> request)
    {
        var response = new List<RetailerNoteDto>();
        response.AddRange(request.Select(tellerResponse => new RetailerNoteDto()
        {
                Description = tellerResponse.Description
        }));

        return response;
    }

    public static CompanyDto ToCompanyDto(this CreateCompanyRequest request)
    => new()
    {
        BBBEEAffidavit = request.BBBEEAffidavit,
        BBBEECertificate = request.BBBEECertificate,
        BillToParentCompanyId = request.BillToParentCompanyId,
        BusinessCategory = request.BusinessCategory,
        CKRegNo = request.CKRegNo,
        Code = request.Code,
        CompanyTypeId = request.CompanyTypeId,
        EvoClientId = request.EvoClientId,
        EvoIntegrated = request.EvoIntegrated,
        HeadOfficeCompId = request.HeadOfficeCompId,
        IsExported = request.IsExported,
        IsVatRegistered = request.IsVatRegistered,
        LibraryDir = request.LibraryDir,
        MerchantId = request.MerchantId,
        ParentCompanyId = request.ParentCompanyId,
        RefCompanyId = request.RefCompanyId,
        RegionId = request.RegionId,
        RetailerName = request.RetailerName,
        SequenceNumber = request.SequenceNumber,
        TaxName = request.TaxName,
        TradingAs = request.TradingAs,
        VatRegNumber = request.VatRegNumber
    };
}