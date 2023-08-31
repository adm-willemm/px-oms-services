using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using OMS.WMS.Retailer.Data.Requests.Address;
using OMS.WMS.Retailer.Data.Requests.Companies;
using OMS.WMS.Retailer.Data.Requests.Contact;
using OMS.WMS.Retailer.Data.Requests.Retailer;
using OMS.WMS.Retailer.Data.Requests.RetailerNotes;

namespace OMS.WMS.Retailer.Data;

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

    public static RetailerTellerDto ToRetailerTellerDto(this CreateTellerRequest request, Guid retailerProfileId)
    => new()
    {
        DefaultLangCode = request.DefaultLangCode,
        FinancialClass = request.FinancialClass,
        TellerType = request.TellerType,
        TellerNumber = request.TellerNumber,
        TemplateName = request.TemplateName,
        RetailerId = retailerProfileId,
        IsSST = request.IsSST
    };

    public static RetailerTerminalDto ToRetailerTerminalDto(this CreateTerminalRequest request, Guid retailerProfileId)
    => new()
    {
        TemplateName = request.TemplateName,
        TerminalNumber = request.TerminalNumber,
        FinancialClass = request.FinancialClass,
        CommisionClass = request.CommisionClass,
        ActivationDate = request.ActivationDate,
        TerminalTypeId = request.TerminalTypeId,
        InventoryId = request.InventoryId,
        RetailerId = retailerProfileId,
        RetailerTellerId = request.RetailerTellerId
    };
    #endregion

    #region Company
    public static CompanyDto ToCompanyDto(this CreateCompanyRequest request)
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
        RetailerName = request.RetailerName,
        SequenceNumber = request.SequenceNumber,
        TaxName = request.TaxName,
        TradingAs = request.TradingAs,
        VatRegNumber = request.VatRegNumber,
        RefCompanyId = request.RefCompanyId
    };

    public static CompanyDto ToCompanyDto(this CreateCompanyBranchRequest request, Guid companyId)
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
        RetailerName = request.RetailerName,
        SequenceNumber = request.SequenceNumber,
        TaxName = request.TaxName,
        TradingAs = request.TradingAs,
        VatRegNumber = request.VatRegNumber,
        BillToParentCompanyId = request.BillToParentCompanyId,
        ParentCompanyId = companyId,
        RefCompanyId = request.RefCompanyId,
        HeadOfficeCompId = request.HeadOfficeCompId
    };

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

    public static AddressDto ToAddressDto(this CreateAddressRequest createAddressRequest)
    => new()
    {
        AddressTypeId = createAddressRequest.AddressTypeId,
        City = createAddressRequest.City,
        GPSCoOrdinates = createAddressRequest?.GPSCoOrdinates,
        Line1 = createAddressRequest.Line1,
        Line2 = createAddressRequest.Line2,
        Line3 = createAddressRequest.Line3,
        Line4 = createAddressRequest.Line4,
        LinkId = createAddressRequest.LinkId,
        PostalCode = createAddressRequest.PostalCode,
        RegionId = createAddressRequest.RegionId
    };
    #endregion

    #region Person
    public static PersonDto ToPersonDto(this CreatePersonRequest createPersonRequest, Guid companyId)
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
    public static RetailerNote ToRetailerNotesDb(this CreateRetailerNoteRequest request, Guid retailerId)
    => new()
    {
       RetailerId = retailerId,
       Description = request.Description,
    };

    #endregion
}