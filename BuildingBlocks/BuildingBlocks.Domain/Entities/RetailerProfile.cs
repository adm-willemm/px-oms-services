using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class RetailerProfile
{
    public Guid CompanyId { get; set; }

    public int? RetailerStatusId { get; set; }

    public int? RetailerTypeId { get; set; }

    public string RetailerId { get; set; } = null!;

    public string? ReportToRetailerId { get; set; }

    public string? BillToRetailerId { get; set; }

    public string? Code { get; set; }

    public int? OnlineTypeId { get; set; }

    public string? ESConnectId { get; set; }

    public string? OnlinePriv { get; set; }

    public int? ITCRiskTypeId { get; set; }

    public double? ITCRiskScore { get; set; }

    public decimal? DepositAmount { get; set; }

    public decimal? PrefundDeposit { get; set; }

    public DateTime? DepositPaid { get; set; }

    public string? DepositReference { get; set; }

    public DateTime? TerminalInstructionDate { get; set; }

    public string? DDRID { get; set; }

    public int? RouteNumber { get; set; }

    public bool IsAutoCash { get; set; }

    public DateTimeOffset? ContractExpiryDate { get; set; }

    public int? CommissionClassId { get; set; }

    public int? CashingTypeId { get; set; }

    public int? StoreTypeId { get; set; }

    public string? StoreType { get; set; }

    public int? B2BChannelId { get; set; }

    public string? ApprovedBy { get; set; }

    public int? MagisterialDistrictId { get; set; }

    public string? SalesClass { get; set; }

    public int? ParticipateCodeOfPract { get; set; }

    public string? APPC { get; set; }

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

    public string? mig_b2b_alias { get; set; }

    public string? mig_store_typ { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public bool? Prefunded { get; set; }

    public decimal? WeeklySalesLimit { get; set; }

    public virtual CashingType? CashingType { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual FinancialClass? FinancialClass { get; set; }

    public virtual ITCRiskType? ITCRiskType { get; set; }

    public virtual District? MagisterialDistrict { get; set; }

    public virtual OnlineType? OnlineType { get; set; }

    public virtual ICollection<RetailerNote> RetailerNotes { get; } = new List<RetailerNote>();

    public virtual RetailerStatus? RetailerStatus { get; set; }

    public virtual ICollection<RetailerTeller> RetailerTellers { get; } = new List<RetailerTeller>();

    public virtual ICollection<RetailerTerminal> RetailerTerminals { get; } = new List<RetailerTerminal>();

    public virtual RetailerType? RetailerType { get; set; }

    public virtual StoreType? StoreTypeNavigation { get; set; }
}
