using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IRetailerUtilityService
{
    Task<IEnumerable<RetailerType>> GetRetailerTypes();
    Task<IEnumerable<StoreType>> GetStoreTypes();
    Task<IEnumerable<PaymentMethod>> GetPaymentMethods();
    Task<IEnumerable<FinancialClass>> GetFinancialClasses();
    Task<IEnumerable<CommissionClass>> GetCommissionClasses();
    Task<IEnumerable<TerminalType>> GetTerminalTypes();
    Task<IEnumerable<TellerType>> GetTellerTypes();

    Task<AddressType> CreateAddressType(AddressType model, CancellationToken token = default);

    Task<bool> UpdateAddressType(AddressType model, CancellationToken token = default);

    Task<AddressType> GetAddressTypeById(int Id, CancellationToken token = default);

    Task<BankAccountType> CreateBankAccountType(BankAccountType model, CancellationToken token = default);

    Task<bool> UpdateBankAccountType(BankAccountType model, CancellationToken token = default);

    Task<BankAccountType> GetBankAccountTypeById(int Id, CancellationToken token = default);

    Task<CashingType> CreateCashingType(CashingType model, CancellationToken token = default);

    Task<bool> UpdateCashingType(CashingType model, CancellationToken token = default);

    Task<CashingType> GetCashingTypeById(int Id, CancellationToken token = default);

    Task<CompanyType> CreateCompanyType(CompanyType model, CancellationToken token = default);

    Task<bool> UpdateCompanyType(CompanyType model, CancellationToken token = default);

    Task<CompanyType> GetCompanyTypeById(int Id, CancellationToken token = default);

    Task<CRMCaseProblemType> CreateCRMCaseProblemType(CRMCaseProblemType model, CancellationToken token = default);

    Task<bool> UpdateCRMCaseProblemType(CRMCaseProblemType model, CancellationToken token = default);

    Task<CRMCaseProblemType> GetCRMCaseProblemTypeById(int Id, CancellationToken token = default);

    Task<CRMCaseRequestType> CreateCRMCaseRequestType(CRMCaseRequestType model, CancellationToken token = default);

    Task<bool> UpdateCRMCaseRequestType(CRMCaseRequestType model, CancellationToken token = default);

    Task<CRMCaseRequestType> GetCRMCaseRequestTypeById(int Id, CancellationToken token = default);

    Task<CRMCaseResolutionType> CreateCRMCaseResolutionType(CRMCaseResolutionType model, CancellationToken token = default);

    Task<bool> UpdateCRMCaseResolutionType(CRMCaseResolutionType model, CancellationToken token = default);

    Task<CRMCaseResolutionType> GetCRMCaseResolutionTypeById(int Id, CancellationToken token = default);

    Task<CRMCaseServiceType> CreateCRMCaseServiceType(CRMCaseServiceType model, CancellationToken token = default);

    Task<bool> UpdateCRMCaseServiceType(CRMCaseServiceType model, CancellationToken token = default);

    Task<CRMCaseServiceType> GetCRMCaseServiceTypeById(int Id, CancellationToken token = default);

    Task<CRMCaseType> CreateCRMCaseType(CRMCaseType model, CancellationToken token = default);

    Task<bool> UpdateCRMCaseType(CRMCaseType model, CancellationToken token = default);

    Task<CRMCaseType> GetCRMCaseTypeById(int Id, CancellationToken token = default);

    Task<ITCRiskType> CreateITCRiskType(ITCRiskType model, CancellationToken token = default);

    Task<bool> UpdateITCRiskType(ITCRiskType model, CancellationToken token = default);

    Task<ITCRiskType> GetITCRiskTypeById(int Id, CancellationToken token = default);

    Task<JobCardType> CreateJobCardType(JobCardType model, CancellationToken token = default);

    Task<bool> UpdateJobCardType(JobCardType model, CancellationToken token = default);

    Task<JobCardType> GetJobCardTypeById(int Id, CancellationToken token = default);

    Task<OnlineType> CreateOnlineType(OnlineType model, CancellationToken token = default);

    Task<bool> UpdateOnlineType(OnlineType model, CancellationToken token = default);

    Task<OnlineType> GetOnlineTypeById(int Id, CancellationToken token = default);

    Task<RetailerType> CreateRetailerType(RetailerType model, CancellationToken token = default);

    Task<bool> UpdateRetailerType(RetailerType model, CancellationToken token = default);

    Task<RetailerType> GetRetailerTypeById(int Id, CancellationToken token = default);

    Task<StoreType> CreateStoreType(StoreType model, CancellationToken token = default);

    Task<bool> UpdateStoreType(StoreType model, CancellationToken token = default);

    Task<StoreType> GetStoreTypeById(int Id, CancellationToken token = default);

    Task<TellerType> CreateTellerType(TellerType model, CancellationToken token = default);

    Task<bool> UpdateTellerType(TellerType model, CancellationToken token = default);

    Task<TellerType> GetTellerTypeById(int Id, CancellationToken token = default);

    Task<WHTType> CreateWHTType(WHTType model, CancellationToken token = default);

    Task<bool> UpdateWHTType(WHTType model, CancellationToken token = default);

    Task<WHTType> GetWHTTypeById(int Id, CancellationToken token = default);

    Task<WHTClass> CreateWHTClass(WHTClass model, CancellationToken token = default);

    Task<bool> UpdateWHTClass(WHTClass model, CancellationToken token = default);

    Task<WHTClass> GetWHTClassById(int Id, CancellationToken token = default);

    Task<VATType> CreateVATType(VATType model, CancellationToken token = default);

    Task<bool> UpdateVATType(VATType model, CancellationToken token = default);

    Task<VATType> GetVATTypeById(int Id, CancellationToken token = default);

    Task<DocumentType> CreateDocumentType(DocumentType model, CancellationToken token = default);

    Task<bool> UpdateDocumentType(DocumentType model, CancellationToken token = default);

    Task<DocumentType> GetDocumentTypeById(int Id, CancellationToken token = default);

    Task<ProductType> CreateProductType(ProductType model, CancellationToken token = default);

    Task<bool> UpdateProductType(ProductType model, CancellationToken token = default);

    Task<ProductType> GetProductTypeById(int Id, CancellationToken token = default);

    Task<StockTicketType> CreateStockTicketType(StockTicketType model, CancellationToken token = default);

    Task<bool> UpdateStockTicketType(StockTicketType model, CancellationToken token = default);

    Task<StockTicketType> GetStockTicketTypeById(int Id, CancellationToken token = default);

    Task<TerminalType> CreateTerminalType(TerminalType model, CancellationToken token = default);

    Task<bool> UpdateTerminalType(TerminalType model, CancellationToken token = default);

    Task<TerminalType> GetTerminalTypeById(int Id, CancellationToken token = default);

    Task<WarehouseType> CreateWarehouseType(WarehouseType model, CancellationToken token = default);

    Task<bool> UpdateWarehouseType(WarehouseType model, CancellationToken token = default);

    Task<WarehouseType> GetWarehouseTypeById(int Id, CancellationToken token = default);

    Task<B2BChannel> CreateB2BChannel(B2BChannel model, CancellationToken token = default);

    Task<bool> UpdateB2BChannel(B2BChannel model, CancellationToken token = default);

    Task<B2BChannel> GetB2BChannelById(int Id, CancellationToken token = default);

    Task<Currency> CreateCurrency(Currency model, CancellationToken token = default);

    Task<bool> UpdateCurrency(Currency model, CancellationToken token = default);

    Task<Currency> GetCurrencyById(int Id, CancellationToken token = default);

    Task<TemplateName> CreateTemplateName(TemplateName model, CancellationToken token = default);

    Task<bool> UpdateTemplateName(TemplateName model, CancellationToken token = default);

    Task<TemplateName> GetTemplateNameById(int Id, CancellationToken token = default);

    Task<SalesArea> CreateSalesArea(SalesArea model, CancellationToken token = default);

    Task<bool> UpdateSalesArea(SalesArea model, CancellationToken token = default);

    Task<SalesArea> GetSalesAreaById(int Id, CancellationToken token = default);

    Task<District> CreateMagisterialDistrict(District model, CancellationToken token = default);

    Task<bool> UpdateMagisterialDistrict(District model, CancellationToken token = default);

    Task<District> GetMagisterialDistrictById(int Id, CancellationToken token = default);

    Task<Region> CreateRegion(Region model, CancellationToken token = default);

    Task<bool> UpdateRegion(Region model, CancellationToken token = default);

    Task<Region> GetRegionById(Guid Id, CancellationToken token = default);

    Task<BusinessCategory> CreateBusinessCategory(BusinessCategory model, CancellationToken token = default);

    Task<bool> UpdateBusinessCategory(BusinessCategory model, CancellationToken token = default);

    Task<BusinessCategory> GetBusinessCategoryById(int Id, CancellationToken token = default);

    Task<Designation> CreateDesignation(Designation model, CancellationToken token = default);

    Task<bool> UpdateDesignation(Designation model, CancellationToken token = default);

    Task<Designation> GetDesignationById(int Id, CancellationToken token = default);

    Task<FinancialClass> CreateFinancialClass(FinancialClass model, CancellationToken token = default);

    Task<bool> UpdateFinancialClass(FinancialClass model, CancellationToken token = default);

    Task<FinancialClass> GetFinancialClassById(int Id, CancellationToken token = default);

    Task<PaymentMethod> CreatePaymentMethod(PaymentMethod model, CancellationToken token = default);

    Task<bool> UpdatePaymentMethod(PaymentMethod model, CancellationToken token = default);

    Task<PaymentMethod> GetPaymentMethodById(int Id, CancellationToken token = default);

    Task<GroupOption> CreateGroupOption(GroupOption model, CancellationToken token = default);

    Task<bool> UpdateGroupOption(GroupOption model, CancellationToken token = default);

    Task<GroupOption> GetGroupOptionById(int Id, CancellationToken token = default);

    Task<KeyAccountOption> CreateKeyAccountOption(KeyAccountOption model, CancellationToken token = default);

    Task<bool> UpdateKeyAccountOption(KeyAccountOption model, CancellationToken token = default);

    Task<KeyAccountOption> GetKeyAccountOptionById(int Id, CancellationToken token = default);

    Task<DocumentCategory> CreateDocumentCategory(DocumentCategory model, CancellationToken token = default);

    Task<bool> UpdateDocumentCategory(DocumentCategory model, CancellationToken token = default);

    Task<DocumentCategory> GetDocumentCategoryById(int Id, CancellationToken token = default);

    Task<ProductCategory> CreateProductCategory(ProductCategory model, CancellationToken token = default);

    Task<bool> UpdateProductCategory(ProductCategory model, CancellationToken token = default);

    Task<ProductCategory> GetProductCategoryById(int Id, CancellationToken token = default);

    Task<ProductClass> CreateProductClass(ProductClass model, CancellationToken token = default);

    Task<bool> UpdateProductClass(ProductClass model, CancellationToken token = default);

    Task<ProductClass> GetProductClassById(int Id, CancellationToken token = default);

    Task<Province> CreateProvince(Province model, CancellationToken token = default);

    Task<bool> UpdateProvince(Province model, CancellationToken token = default);

    Task<Province> GetProvinceById(int Id, CancellationToken token = default);

    Task<Country> CreateCountry(Country model, CancellationToken token = default);

    Task<bool> UpdateCountry(Country model, CancellationToken token = default);

    Task<Country> GetCountryById(int Id, CancellationToken token = default);

    Task<UOM> CreateUOM(UOM model, CancellationToken token = default);

    Task<bool> UpdateUOM(UOM model, CancellationToken token = default);

    Task<UOM> GetUOMById(int Id, CancellationToken token = default);

    Task<UOMCategory> CreateUOMCategory(UOMCategory model, CancellationToken token = default);

    Task<bool> UpdateUOMCategory(UOMCategory model, CancellationToken token = default);

    Task<UOMCategory> GetUOMCategoryById(int Id, CancellationToken token = default);

    Task<ApprovalType> CreateApprovalType(ApprovalType model, CancellationToken token = default);

    Task<bool> UpdateApprovalType(ApprovalType model, CancellationToken token = default);

    Task<ApprovalType> GetApprovalTypeById(int Id, CancellationToken token = default);

    Task<CommissionClass> CreateCommissionClass(CommissionClass model, CancellationToken token = default);

    Task<bool> UpdateCommissionClass(CommissionClass model, CancellationToken token = default);

    Task<CommissionClass> GetCommissionClassById(int Id, CancellationToken token = default);
}