using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities.RetailerEntities;

public partial class RetailerInfo
{
    public Guid RetailerId { get; set; }

    public string StoreType { get; set; } = null!;

    public string CashingType { get; set; } = null!;

    public string CommissionClass { get; set; } = null!;

    public string B2BChannelId { get; set; } = null!;

    public string BusinessCategory { get; set; } = null!;

    public DateTimeOffset? ContractExpiryDate { get; set; }

    public string? ChainStoreNumber { get; set; }

    public bool IsAutoCash { get; set; }

    public bool IsVatRegistered { get; set; }

    public string VatRegNumber { get; set; } = null!;

    public string TaxName { get; set; } = null!;

    public string OnlineType { get; set; } = null!;

    public string ITCRiskType { get; set; } = null!;

    public double ITCRiskScore { get; set; }

    public string LibraryDir { get; set; } = null!;

    public string ApprovedBy { get; set; } = null!;

    public string MerchantId { get; set; } = null!;

    public string? HeadOfficeCompId { get; set; }

    public string OnlinePriv { get; set; } = null!;

    public string MagisterialDistrict { get; set; } = null!;

    public string? APPC { get; set; }

    public int RouteNumber { get; set; }

    public string? SequenceNumber { get; set; }

    public string? GroupNo { get; set; }

    public string? SalesClass { get; set; }

    public string DepositAmount { get; set; } = null!;

    public DateTime? DepositPaid { get; set; }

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

    public int? ParticipateCodeOfPract { get; set; }

    public string? DDRID { get; set; }

    public string? NonVAT { get; set; }

    public string? BBBEECertificate { get; set; }

    public string? BBBEEAffidavit { get; set; }

    public string? EvoClientId { get; set; }

    public string? EvoIntegrated { get; set; }

    public virtual Retailer Retailer { get; set; } = null!;
}
