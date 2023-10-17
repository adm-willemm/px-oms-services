using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Data.Requests.Retailers;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class UpdateRetailerProfileHandler : IRequestHandler<UpdateRetailerProfileCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public UpdateRetailerProfileHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(UpdateRetailerProfileCommand request, CancellationToken cancellationToken)
    {
        var updateRetailerProfileRequest = request.UpdateRetailerProfileRequest;
        var response = await _retailerService.GetRetailerById(updateRetailerProfileRequest.RetailerId);
        if (response.IsNull())
            return OMSResponse.CustomExistsResponse(response);

        response = UpdateRetailerProfile(response, request.UpdateRetailerProfileRequest);
        if (!await _retailerService.UpdateRetailerProfile(response))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(response.Adapt<RetailerProfileDto>());
    }

    private static RetailerProfile UpdateRetailerProfile(RetailerProfile retailerProfile, UpdateRetailerProfileRequest updateRetailerProfileRequest)
    {
        retailerProfile.RetailerTypeId = updateRetailerProfileRequest.RetailerTypeId;
        retailerProfile.OnlineType = updateRetailerProfileRequest.OnlineType;
        retailerProfile.OnlinePriv = updateRetailerProfileRequest.OnlinePriv;
        retailerProfile.ITCRiskType = updateRetailerProfileRequest.ITCRiskType;
        retailerProfile.ITCRiskScore = updateRetailerProfileRequest.ITCRiskScore;
        retailerProfile.DepositAmount = updateRetailerProfileRequest.DepositAmount;
        retailerProfile.DepositPaid = updateRetailerProfileRequest.DepositPaid;
        retailerProfile.DDRID = updateRetailerProfileRequest.DDRID;
        retailerProfile.RouteNumber = updateRetailerProfileRequest.RouteNumber;
        retailerProfile.IsAutoCash = updateRetailerProfileRequest.IsAutoCash;
        retailerProfile.ContractExpiryDate = updateRetailerProfileRequest.ContractExpiryDate;
        retailerProfile.CommissionClass = updateRetailerProfileRequest.CommissionClass;
        retailerProfile.CashingType = updateRetailerProfileRequest.CashingType;
        retailerProfile.StoreTypeId = updateRetailerProfileRequest.StoreTypeId;
        retailerProfile.StoreType = updateRetailerProfileRequest.StoreType;
        retailerProfile.B2BChannelId = updateRetailerProfileRequest.B2BChannelId;
        retailerProfile.ApprovedBy = updateRetailerProfileRequest.ApprovedBy;
        retailerProfile.MagisterialDistrict = updateRetailerProfileRequest.MagisterialDistrict;
        retailerProfile.SalesClass = updateRetailerProfileRequest.SalesClass;
        retailerProfile.ParticipateCodeOfPract = updateRetailerProfileRequest.ParticipateCodeOfPract;
        retailerProfile.APPC = updateRetailerProfileRequest.APPC;
        retailerProfile.PaymentTypeId = updateRetailerProfileRequest.PaymentTypeId;
        retailerProfile.FinancialClassId = updateRetailerProfileRequest.FinancialClassId;
        retailerProfile.PlayStationG1 = updateRetailerProfileRequest.PlayStationG1;
        retailerProfile.PlayStationG2 = updateRetailerProfileRequest.PlayStationG2;
        retailerProfile.BetslipHolder = updateRetailerProfileRequest.BetslipHolder;
        retailerProfile.EaziwinBetslipHolder1 = updateRetailerProfileRequest.EaziwinBetslipHolder1;
        retailerProfile.EaziwinBetslipHolder2 = updateRetailerProfileRequest.EaziwinBetslipHolder2;
        retailerProfile.EaziwinBetslipHolder3 = updateRetailerProfileRequest.EaziwinBetslipHolder3;
        retailerProfile.PavementFlags = updateRetailerProfileRequest.PavementFlags;
        retailerProfile.PavementFlagsBase = updateRetailerProfileRequest.PavementFlagsBase;
        retailerProfile.TelescopicFlags = updateRetailerProfileRequest.TelescopicFlags;
        retailerProfile.WallMount = updateRetailerProfileRequest.WallMount;
        retailerProfile.JackpotSignAndSleeve = updateRetailerProfileRequest.JackpotSignAndSleeve;
        retailerProfile.AFramePavementSigns = updateRetailerProfileRequest.AFramePavementSigns;
        retailerProfile.RetailerManual = updateRetailerProfileRequest.RetailerManual;
        retailerProfile.A3Frame = updateRetailerProfileRequest.A3Frame;
        retailerProfile.GidaniSidewalkFlag = updateRetailerProfileRequest.GidaniSidewalkFlag;
        retailerProfile.GidaniPlaystation = updateRetailerProfileRequest.GidaniPlaystation;
        retailerProfile.GidaniJackpotSign = updateRetailerProfileRequest.GidaniJackpotSign;
        retailerProfile.GidaniWallmountSign = updateRetailerProfileRequest.GidaniWallmountSign;
        retailerProfile.AgeComplianceSticker = updateRetailerProfileRequest.AgeComplianceSticker;
        return retailerProfile;
    }
}