using BuildingBlocks.Domain;
using OMS.WMS.Retailer.Data.Requests;
using OMS.WMS.Retailer.Data.Responses;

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
}