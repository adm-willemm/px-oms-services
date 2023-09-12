using OMS.WMS.Retailer.Data.Responses.Companies;
using OMS.WMS.Retailer.Data.Responses.FinancialClasses;

namespace OMS.WMS.Retailer.Data.Responses.Retailers;

public class RetailerProfileResponse
{
    public Guid CompanyId { get; set; }
    public int RetailerStatusId { get; set; }
    public int RetailerTypeId { get; set; }
    public string RetailerId { get; set; } = null!;
    public string OnlineType { get; set; } = null!;
    public string OnlinePriv { get; set; } = null!;
    public string ITCRiskType { get; set; } = null!;
    public double ITCRiskScore { get; set; }
    public string DepositAmount { get; set; } = null!;
    public DateTime? DepositPaid { get; set; }
    public string DDRID { get; set; }
    public int RouteNumber { get; set; }
    public bool IsAutoCash { get; set; }
    public DateTimeOffset? ContractExpiryDate { get; set; }
    public string CommissionClass { get; set; } = null!;
    public string CashingType { get; set; } = null!;
    public int? StoreTypeId { get; set; }
    public string StoreType { get; set; } = null!;
    public string B2BChannelId { get; set; } = null!;
    public string ApprovedBy { get; set; } = null!;
    public string MagisterialDistrict { get; set; } = null!;
    public string SalesClass { get; set; }
    public int? ParticipateCodeOfPract { get; set; }
    public string APPC { get; set; }
    public int? PaymentTypeId { get; set; }
    public int? FinancialClassId { get; set; }
    public int? PlayStationG1 { get; set; }
    public int? PlayStationG2 { get; set; }
    public int? BetslipHolder { get; set; }
    public int? EaziwinBetslipHolder1 { get; set; }
    public int? EaziwinBetslipHolder2 { get; set; }
    public int? EaziwinBetslipHolder3 { get; set; }
    public int? PavementFlags { get; set; }
    public int? PavementFlagsBase { get; set; }
    public int? TelescopicFlags { get; set; }
    public int? WallMount { get; set; }
    public int? JackpotSignAndSleeve { get; set; }
    public int? AFramePavementSigns { get; set; }
    public int? RetailerManual { get; set; }
    public int? A3Frame { get; set; }
    public int? GidaniSidewalkFlag { get; set; }
    public int? GidaniPlaystation { get; set; }
    public int? GidaniJackpotSign { get; set; }
    public int? GidaniWallmountSign { get; set; }
    public int? AgeComplianceSticker { get; set; }
    public CompanyProfileResponse Company { get; set; }
    public FinancialClassResponse FinancialClass { get; set; }
    public RetailerTypeResponse RetailerType { get; set; }
    public StoreTypeResponse StoreTypeNavigation { get; set; }
}