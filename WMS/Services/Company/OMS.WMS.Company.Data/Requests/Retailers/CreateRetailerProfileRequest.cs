//namespace OMS.WMS.Company.Data.Requests.Retailer;

////public class CreateRetailerProfileRequest
////{
////    public string Code { get; set; }
////    public Guid CompanyId { get; set; }
////    public int RetailerTypeId { get; set; }
////    public string RetailerId { get; set; } = null!;
////    public string OnlineType { get; set; } = null!;
////    public string OnlinePriv { get; set; } = null!;
////    public string ITCRiskType { get; set; } = null!;
////    public double ITCRiskScore { get; set; } = 5.0;
////    public string DepositAmount { get; set; } = null!;
////    public bool IsAutoCash { get; set; } = true;
////    public string CommissionClass { get; set; } = null!;
////    public string CashingType { get; set; } = null!;
////    public int StoreTypeId { get; set; }
////    public string StoreType { get; set; }
////    public string MagisterialDistrict { get; set; } = null!;
////    public int PaymentTypeId { get; set; }
////    public int FinancialClassId { get; set; }
////    public int RetailerStatusId { get; set; }
////    private readonly string approvedBy;
////    public string ApprovedBy
////    {
////        get { return approvedBy; }
////    }
////    private readonly bool isActive;
////    public bool IsActive
////    {
////        get { return isActive; }
////    }
////    private readonly bool isDeleted;
////    public  bool IsDeleted
////    {
////        get { return isDeleted; }
////    }
////    public CreateRetailerProfileRequest()
////    {
////        isActive = true;
////        isDeleted = false;
////        approvedBy = Guid.NewGuid().ToString()[..6];
////    }
////}
