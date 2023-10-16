namespace OMS.WMS.Company.Data.Requests.Retailer;

public class CreateRetailerProfileRequest
{
    public Guid CompanyId { get; set; }
    public int RetailerTypeId { get; set; }
    public string RetailerId { get; set; } = null!;
    public string OnlineType { get; set; } = null!;
    public string OnlinePriv { get; set; } = null!;
    public string ITCRiskType { get; set; } = null!;
    public double ITCRiskScore { get; set; } = 5.0;
    public string DepositAmount { get; set; } = null!;
    public DateTime? DepositPaid { get; set; } = DateTime.Now.AddDays(-7);
    public string DDRID { get; set; }
    public int RouteNumber { get; set; } = 24332;
    public bool IsAutoCash { get; set; } = true;
    public DateTimeOffset? ContractExpiryDate { get; set; } = DateTimeOffset.Now.AddDays(7);
    public string CommissionClass { get; set; } = null!;
    public string CashingType { get; set; } = null!;
    public int StoreTypeId { get; set; }
    public string StoreType { get; set; }
    public string B2BChannelId { get; set; } = null!;
    public string MagisterialDistrict { get; set; } = null!;
    public string SalesClass { get; set; }
    public int ParticipateCodeOfPract { get; set; } = 243;
    public string APPC { get; set; }
    public int PaymentTypeId { get; set; }
    public int FinancialClassId { get; set; } = 2432;
    public int PlayStationG1 { get; set; } = 2432;
    public int PlayStationG2 { get; set; } = 2432;
    public int BetslipHolder { get; set; } = 2432;
    public int EaziwinBetslipHolder1 { get; set; } = 2432;
    public int EaziwinBetslipHolder2 { get; set; } = 2432;
    public int EaziwinBetslipHolder3 { get; set; } = 2432;
    public int PavementFlags { get; set; } = 243;
    public int PavementFlagsBase { get; set; } = 2432;
    public int TelescopicFlags { get; set; } = 2432;
    public int WallMount { get; set; } = 2432;
    public int JackpotSignAndSleeve { get; set; } = 2432;
    public int AFramePavementSigns { get; set; } = 2432;
    public int A3Frame { get; set; } = 2432;
    public int GidaniSidewalkFlag { get; set; } = 2432;
    public int GidaniPlaystation { get; set; } = 2432;
    public int GidaniJackpotSign { get; set; } = 2432;
    public int GidaniWallmountSign { get; set; } = 2432;
    public int AgeComplianceSticker { get; set; } = 21;
}