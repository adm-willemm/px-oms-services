using BuildingBlocks.Domain.Filters;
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

    Task<AddressType> GetAddressTypeByCode(string code, CancellationToken token = default);

    Task<AddressType> GetAddressTypeByDescription(string description, CancellationToken token = default);
 

    Task<BankAccountType> CreateBankAccountType(BankAccountType model, CancellationToken token = default);

    Task<bool> UpdateBankAccountType(BankAccountType model, CancellationToken token = default);

    Task<BankAccountType> GetBankAccountTypeById(int Id, CancellationToken token = default);

    Task<BankAccountType> GetBankAccountTypeByCode(string code, CancellationToken token = default);

    Task<BankAccountType> GetBankAccountTypeByDescription(string description, CancellationToken token = default);

    Task<CashingType> CreateCashingType(CashingType model, CancellationToken token = default);

    Task<bool> UpdateCashingType(CashingType model, CancellationToken token = default);

    Task<CashingType> GetCashingTypeById(int Id, CancellationToken token = default);

    Task<CashingType> GetCashingTypeByCode(string code, CancellationToken token = default);

    Task<CashingType> GetCashingTypeByDescription(string description, CancellationToken token = default);

    Task<CompanyType> CreateCompanyType(CompanyType model, CancellationToken token = default);

    Task<bool> UpdateCompanyType(CompanyType model, CancellationToken token = default);

    Task<CompanyType> GetCompanyTypeById(int Id, CancellationToken token = default);

    Task<CompanyType> GetCompanyTypeByCode(string code, CancellationToken token = default);

    Task<CompanyType> GetCompanyTypeByDescription(string description, CancellationToken token = default);

    Task<CRMCaseProblemType> CreateCRMCaseProblemType(CRMCaseProblemType model, CancellationToken token = default);

    Task<bool> UpdateCRMCaseProblemType(CRMCaseProblemType model, CancellationToken token = default);

    Task<CRMCaseProblemType> GetCRMCaseProblemTypeById(int Id, CancellationToken token = default);

    Task<CRMCaseProblemType> GetCRMCaseProblemTypeByCode(string code, CancellationToken token = default);

    Task<CRMCaseProblemType> GetCRMCaseProblemTypeByDescription(string description, CancellationToken token = default);

    Task<CRMCaseRequestType> CreateCRMCaseRequestType(CRMCaseRequestType model, CancellationToken token = default);

    Task<bool> UpdateCRMCaseRequestType(CRMCaseRequestType model, CancellationToken token = default);

    Task<CRMCaseRequestType> GetCRMCaseRequestTypeById(int Id, CancellationToken token = default);

    Task<CRMCaseRequestType> GetCRMCaseRequestTypeByCode(string code, CancellationToken token = default);

    Task<CRMCaseRequestType> GetCRMCaseRequestTypeByDescription(string description, CancellationToken token = default);

    Task<CRMCaseResolutionType> CreateCRMCaseResolutionType(CRMCaseResolutionType model, CancellationToken token = default);

    Task<bool> UpdateCRMCaseResolutionType(CRMCaseResolutionType model, CancellationToken token = default);

    Task<CRMCaseResolutionType> GetCRMCaseResolutionTypeById(int Id, CancellationToken token = default);

    Task<CRMCaseResolutionType> GetCRMCaseResolutionTypeByCode(string code, CancellationToken token = default);

    Task<CRMCaseResolutionType> GetCRMCaseResolutionTypeByDescription(string description, CancellationToken token = default);

    Task<CRMCaseServiceType> CreateCRMCaseServiceType(CRMCaseServiceType model, CancellationToken token = default);

    Task<bool> UpdateCRMCaseServiceType(CRMCaseServiceType model, CancellationToken token = default);

    Task<CRMCaseServiceType> GetCRMCaseServiceTypeById(int Id, CancellationToken token = default);

    Task<CRMCaseServiceType> GetCRMCaseServiceTypeByCode(string code, CancellationToken token = default);

    Task<CRMCaseServiceType> GetCRMCaseServiceTypeByDescription(string description, CancellationToken token = default);

    Task<CRMCaseType> CreateCRMCaseType(CRMCaseType model, CancellationToken token = default);

    Task<bool> UpdateCRMCaseType(CRMCaseType model, CancellationToken token = default);

    Task<CRMCaseType> GetCRMCaseTypeById(int Id, CancellationToken token = default);

    Task<CRMCaseType> GetCRMCaseTypeByCode(string code, CancellationToken token = default);

    Task<CRMCaseType> GetCRMCaseTypeByDescription(string description, CancellationToken token = default);

    Task<ITCRiskType> CreateITCRiskType(ITCRiskType model, CancellationToken token = default);

    Task<bool> UpdateITCRiskType(ITCRiskType model, CancellationToken token = default);

    Task<ITCRiskType> GetITCRiskTypeById(int Id, CancellationToken token = default);

    Task<ITCRiskType> GetITCRiskTypeByCode(string code, CancellationToken token = default);

    Task<ITCRiskType> GetITCRiskTypeByDescription(string description, CancellationToken token = default);

    Task<JobCardType> CreateJobCardType(JobCardType model, CancellationToken token = default);

    Task<bool> UpdateJobCardType(JobCardType model, CancellationToken token = default);

    Task<JobCardType> GetJobCardTypeById(int Id, CancellationToken token = default);

    Task<JobCardType> GetJobCardTypeByCode(string code, CancellationToken token = default);

    Task<JobCardType> GetJobCardTypeByDescription(string description, CancellationToken token = default);

    Task<OnlineType> CreateOnlineType(OnlineType model, CancellationToken token = default);

    Task<bool> UpdateOnlineType(OnlineType model, CancellationToken token = default);

    Task<OnlineType> GetOnlineTypeById(int Id, CancellationToken token = default);

    Task<OnlineType> GetOnlineTypeByCode(string code, CancellationToken token = default);

    Task<OnlineType> GetOnlineTypeByDescription(string description, CancellationToken token = default);

    Task<RetailerType> CreateRetailerType(RetailerType model, CancellationToken token = default);

    Task<bool> UpdateRetailerType(RetailerType model, CancellationToken token = default);

    Task<RetailerType> GetRetailerTypeById(int Id, CancellationToken token = default);

    Task<RetailerType> GetRetailerTypeByCode(string code, CancellationToken token = default);

    Task<RetailerType> GetRetailerTypeByDescription(string description, CancellationToken token = default);

    Task<StoreType> CreateStoreType(StoreType model, CancellationToken token = default);

    Task<bool> UpdateStoreType(StoreType model, CancellationToken token = default);

    Task<StoreType> GetStoreTypeById(int Id, CancellationToken token = default);

    Task<StoreType> GetStoreTypeByCode(string code, CancellationToken token = default);

    Task<StoreType> GetStoreTypeByDescription(string description, CancellationToken token = default);

    Task<TellerType> CreateTellerType(TellerType model, CancellationToken token = default);

    Task<bool> UpdateTellerType(TellerType model, CancellationToken token = default);

    Task<TellerType> GetTellerTypeById(int Id, CancellationToken token = default);

    Task<TellerType> GetTellerTypeByCode(string code, CancellationToken token = default);

    Task<TellerType> GetTellerTypeByDescription(string description, CancellationToken token = default);

    Task<WHTType> CreateWHTType(WHTType model, CancellationToken token = default);

    Task<bool> UpdateWHTType(WHTType model, CancellationToken token = default);

    Task<WHTType> GetWHTTypeById(int Id, CancellationToken token = default);

    Task<WHTType> GetWHTTypeByCode(string code, CancellationToken token = default);

    Task<WHTType> GetWHTTypeByDescription(string description, CancellationToken token = default);

    Task<WHTClass> CreateWHTClass(WHTClass model, CancellationToken token = default);

    Task<bool> UpdateWHTClass(WHTClass model, CancellationToken token = default);

    Task<WHTClass> GetWHTClassById(int Id, CancellationToken token = default);

    Task<WHTClass> GetWHTClassByCode(string code, CancellationToken token = default);

    Task<WHTClass> GetWHTClassByDescription(string description, CancellationToken token = default);

    Task<VATType> CreateVATType(VATType model, CancellationToken token = default);

    Task<bool> UpdateVATType(VATType model, CancellationToken token = default);

    Task<VATType> GetVATTypeById(int Id, CancellationToken token = default);

    Task<VATType> GetVATTypeByName(string name, CancellationToken token = default);

    Task<VATType> GetVATTypeByDescription(string description, CancellationToken token = default);

    Task<DocumentType> CreateDocumentType(DocumentType model, CancellationToken token = default);

    Task<bool> UpdateDocumentType(DocumentType model, CancellationToken token = default);

    Task<DocumentType> GetDocumentTypeById(int Id, CancellationToken token = default);

    Task<DocumentType> GetDocumentTypeByCode(string code, CancellationToken token = default);

    Task<DocumentType> GetDocumentTypeByDescription(string description, CancellationToken token = default);

    Task<ProductType> CreateProductType(ProductType model, CancellationToken token = default);

    Task<bool> UpdateProductType(ProductType model, CancellationToken token = default);

    Task<ProductType> GetProductTypeById(int Id, CancellationToken token = default);

    Task<ProductType> GetProductTypeByCode(string code, CancellationToken token = default);

    Task<ProductType> GetProductTypeByDescription(string description, CancellationToken token = default);

    Task<StockTicketType> CreateStockTicketType(StockTicketType model, CancellationToken token = default);

    Task<bool> UpdateStockTicketType(StockTicketType model, CancellationToken token = default);

    Task<StockTicketType> GetStockTicketTypeById(int Id, CancellationToken token = default);

    Task<StockTicketType> GetStockTicketTypeByCode(string code, CancellationToken token = default);

    Task<StockTicketType> GetStockTicketTypeByDescription(string description, CancellationToken token = default);

    Task<TerminalType> CreateTerminalType(TerminalType model, CancellationToken token = default);

    Task<bool> UpdateTerminalType(TerminalType model, CancellationToken token = default);

    Task<TerminalType> GetTerminalTypeById(int Id, CancellationToken token = default);

    Task<TerminalType> GetTerminalTypeByCode(string code, CancellationToken token = default);

    Task<TerminalType> GetTerminalTypeByDescription(string description, CancellationToken token = default);

    Task<WarehouseType> CreateWarehouseType(WarehouseType model, CancellationToken token = default);

    Task<bool> UpdateWarehouseType(WarehouseType model, CancellationToken token = default);

    Task<WarehouseType> GetWarehouseTypeById(int Id, CancellationToken token = default);

    Task<WarehouseType> GetWarehouseTypeByCode(string code, CancellationToken token = default);

    Task<WarehouseType> GetWarehouseTypeByDescription(string description, CancellationToken token = default);

    Task<B2BChannel> CreateB2BChannel(B2BChannel model, CancellationToken token = default);

    Task<bool> UpdateB2BChannel(B2BChannel model, CancellationToken token = default);

    Task<B2BChannel> GetB2BChannelById(int Id, CancellationToken token = default);

    Task<B2BChannel> GetB2BChannelByCode(string code, CancellationToken token = default);

    Task<B2BChannel> GetB2BChannelByDescription(string description, CancellationToken token = default);

    Task<Currency> CreateCurrency(Currency model, CancellationToken token = default);

    Task<bool> UpdateCurrency(Currency model, CancellationToken token = default);

    Task<Currency> GetCurrencyById(int Id, CancellationToken token = default);

    Task<Currency> GetCurrencyByCode(string code, CancellationToken token = default);

    Task<Currency> GetCurrencyByDescription(string description, CancellationToken token = default);

    Task<TemplateName> CreateTemplateName(TemplateName model, CancellationToken token = default);

    Task<bool> UpdateTemplateName(TemplateName model, CancellationToken token = default);

    Task<TemplateName> GetTemplateNameById(int Id, CancellationToken token = default);

    Task<TemplateName> GetTemplateNameByCode(string code, CancellationToken token = default);

    Task<TemplateName> GetTemplateNameByDescription(string description, CancellationToken token = default);

    Task<SalesArea> CreateSalesArea(SalesArea model, CancellationToken token = default);

    Task<bool> UpdateSalesArea(SalesArea model, CancellationToken token = default);

    Task<SalesArea> GetSalesAreaById(int Id, CancellationToken token = default);

    Task<SalesArea> GetSalesAreaByCode(string code, CancellationToken token = default);

    Task<SalesArea> GetSalesAreaByDescription(string description, CancellationToken token = default);

    Task<District> CreateMagisterialDistrict(District model, CancellationToken token = default);

    Task<bool> UpdateMagisterialDistrict(District model, CancellationToken token = default);

    Task<District> GetMagisterialDistrictById(int Id, CancellationToken token = default);

    Task<District> GetMagisterialDistrictByCode(string code, CancellationToken token = default);

    Task<District> GettMagisterialDistrictByDescription(string description, CancellationToken token = default);

    Task<Region> CreateRegion(Region model, CancellationToken token = default);

    Task<bool> UpdateRegion(Region model, CancellationToken token = default);

    Task<Region> GetRegionById(Guid Id, CancellationToken token = default);

    Task<Region> GetRegionByCode(string code, CancellationToken token = default);

    Task<Region> GetRegionByDescription(string description, CancellationToken token = default);

    Task<BusinessCategory> CreateBusinessCategory(BusinessCategory model, CancellationToken token = default);

    Task<bool> UpdateBusinessCategory(BusinessCategory model, CancellationToken token = default);

    Task<BusinessCategory> GetBusinessCategoryById(int Id, CancellationToken token = default);

    Task<BusinessCategory> GetBusinessCategoryByCode(string code, CancellationToken token = default);

    Task<BusinessCategory> GetBusinessCategoryByDescription(string description, CancellationToken token = default);

    Task<Designation> CreateDesignation(Designation model, CancellationToken token = default);

    Task<bool> UpdateDesignation(Designation model, CancellationToken token = default);

    Task<Designation> GetDesignationById(int Id, CancellationToken token = default);

    Task<Designation> GetDesignationByCode(string code, CancellationToken token = default);

    Task<Designation> GetDesignationByDescription(string description, CancellationToken token = default);

    Task<FinancialClass> CreateFinancialClass(FinancialClass model, CancellationToken token = default);

    Task<bool> UpdateFinancialClass(FinancialClass model, CancellationToken token = default);

    Task<FinancialClass> GetFinancialClassById(int Id, CancellationToken token = default);

    Task<FinancialClass> GetFinancialClassByCode(string code, CancellationToken token = default);

    Task<FinancialClass> GetFinancialClassByDescription(string description, CancellationToken token = default);

    Task<PaymentMethod> CreatePaymentMethod(PaymentMethod model, CancellationToken token = default);

    Task<bool> UpdatePaymentMethod(PaymentMethod model, CancellationToken token = default);

    Task<PaymentMethod> GetPaymentMethodById(int Id, CancellationToken token = default);

    Task<PaymentMethod> GetPaymentMethodByCode(string code, CancellationToken token = default);

    Task<PaymentMethod> GetPaymentMethodByDescription(string description, CancellationToken token = default);

    Task<GroupOption> CreateGroupOption(GroupOption model, CancellationToken token = default);

    Task<bool> UpdateGroupOption(GroupOption model, CancellationToken token = default);

    Task<GroupOption> GetGroupOptionById(int Id, CancellationToken token = default);

    Task<GroupOption> GetGroupOptionByCode(string code, CancellationToken token = default);

    Task<GroupOption> GetGroupOptionByDescription(string description, CancellationToken token = default);

    Task<KeyAccountOption> CreateKeyAccountOption(KeyAccountOption model, CancellationToken token = default);

    Task<bool> UpdateKeyAccountOption(KeyAccountOption model, CancellationToken token = default);

    Task<KeyAccountOption> GetKeyAccountOptionById(int Id, CancellationToken token = default);

    Task<KeyAccountOption> GetKeyAccountOptionByCode(string code, CancellationToken token = default);

    Task<KeyAccountOption> GetKeyAccountOptionByDescription(string description, CancellationToken token = default);

    Task<DocumentCategory> CreateDocumentCategory(DocumentCategory model, CancellationToken token = default);

    Task<bool> UpdateDocumentCategory(DocumentCategory model, CancellationToken token = default);

    Task<DocumentCategory> GetDocumentCategoryById(int Id, CancellationToken token = default);

    Task<DocumentCategory> GetDocumentCategoryByCode(string code, CancellationToken token = default);

    Task<DocumentCategory> GetDocumentCategoryByDescription(string description, CancellationToken token = default);

    Task<ProductCategory> CreateProductCategory(ProductCategory model, CancellationToken token = default);

    Task<bool> UpdateProductCategory(ProductCategory model, CancellationToken token = default);

    Task<ProductCategory> GetProductCategoryById(int Id, CancellationToken token = default);

    Task<ProductCategory> GetProductCategoryByCode(string code, CancellationToken token = default);

    Task<ProductCategory> GetProductCategoryByDescription(string description, CancellationToken token = default);

    Task<ProductClass> CreateProductClass(ProductClass model, CancellationToken token = default);

    Task<bool> UpdateProductClass(ProductClass model, CancellationToken token = default);

    Task<ProductClass> GetProductClassById(int Id, CancellationToken token = default);

    Task<ProductClass> GetProductClassByCode(string code, CancellationToken token = default);

    Task<ProductClass> GetProductClassByDescription(string description, CancellationToken token = default);

    Task<Province> CreateProvince(Province model, CancellationToken token = default);

    Task<bool> UpdateProvince(Province model, CancellationToken token = default);

    Task<Province> GetProvinceById(int Id, CancellationToken token = default);

    Task<Province> GetProvinceByCode(string code, CancellationToken token = default);

    Task<Province> GetProvinceByDescription(string description, CancellationToken token = default);

    Task<Country> CreateCountry(Country model, CancellationToken token = default);

    Task<bool> UpdateCountry(Country model, CancellationToken token = default);

    Task<Country> GetCountryById(int Id, CancellationToken token = default);

    Task<Country> GetCountryByCode(string code, CancellationToken token = default);

    Task<Country> GetCountryByDescription(string description, CancellationToken token = default);

    Task<UOM> CreateUOM(UOM model, CancellationToken token = default);

    Task<bool> UpdateUOM(UOM model, CancellationToken token = default);

    Task<UOM> GetUOMById(int Id, CancellationToken token = default);

    Task<UOM> GetUOMByCode(string code, CancellationToken token = default);

    Task<UOM> GetUOMByDescription(string description, CancellationToken token = default);

    Task<UOMCategory> CreateUOMCategory(UOMCategory model, CancellationToken token = default);

    Task<bool> UpdateUOMCategory(UOMCategory model, CancellationToken token = default);

    Task<UOMCategory> GetUOMCategoryById(int Id, CancellationToken token = default);

    Task<UOMCategory> GetUOMCategoryByCode(string code, CancellationToken token = default);

    Task<UOMCategory> GetUOMCategoryByDescription(string description, CancellationToken token = default);

    Task<ApprovalType> CreateApprovalType(ApprovalType model, CancellationToken token = default);

    Task<bool> UpdateApprovalType(ApprovalType model, CancellationToken token = default);

    Task<ApprovalType> GetApprovalTypeById(int Id, CancellationToken token = default);

    Task<ApprovalType> GetApprovalTypeByCode(string code, CancellationToken token = default);

    Task<ApprovalType> GetApprovalTypeByDescription(string description, CancellationToken token = default);

    Task<CommissionClass> CreateCommissionClass(CommissionClass model, CancellationToken token = default);

    Task<bool> UpdateCommissionClass(CommissionClass model, CancellationToken token = default);

    Task<CommissionClass> GetCommissionClassById(int Id, CancellationToken token = default);

    Task<CommissionClass> GetCommissionClassByCode(string code, CancellationToken token = default);

    Task<CommissionClass> GetCommissionClassByDescription(string description, CancellationToken token = default);
    Task<IEnumerable<AddressType>> GetAllAddressType(CancellationToken token = default);
    Task<IEnumerable<ApprovalType>> GetAllApprovalType(CancellationToken token = default);
    Task<IEnumerable<B2BChannel>> GetAllB2BChannel(CancellationToken token = default);
    Task<IEnumerable<BankAccountType>> GetAllBankAccountType(CancellationToken token = default);
    Task<IEnumerable<BusinessCategory>> GetAllBusinessCategory(CancellationToken token = default);
    Task<IEnumerable<CashingType>> GetAllCashingType(CancellationToken token = default);
    Task<IEnumerable<CommissionClass>> GetAllCommissionClass(CancellationToken token = default);
    Task<IEnumerable<CompanyType>> GetAllCompanyType(CancellationToken token = default);
    Task<IEnumerable<Country>> GetAllCountry(CancellationToken token = default);
    Task<IEnumerable<CRMCaseProblemType>> GetAllCRMCaseProblemType(CancellationToken token = default);
    Task<IEnumerable<CRMCaseRequestType>> GetAllCRMCaseRequestType(CancellationToken token = default);
    Task<IEnumerable<CRMCaseResolutionType>> GetAllCRMCaseResolutionType(CancellationToken token = default);
    Task<IEnumerable<CRMCaseServiceType>> GetAllCRMCaseServiceType(CancellationToken token = default);
    Task<IEnumerable<CRMCaseType>> GetAllCRMCaseType(CancellationToken token = default);
    Task<IEnumerable<Currency>> GetAllCurrency(CancellationToken token = default);
    Task<IEnumerable<Designation>> GetAllDesignation(CancellationToken token = default);
    Task<IEnumerable<District>> GetAllDistrict(CancellationToken token = default);

    Task<IEnumerable<DocumentCategory>> GetAllDocumentCategory(CancellationToken token = default);

    Task<IEnumerable<DocumentType>> GetAllDocumentType(CancellationToken token = default);
    Task<IEnumerable<FinancialClass>> GetAllFinancialClass(CancellationToken token = default);
    Task<IEnumerable<GroupOption>> GetAllGroupOption(CancellationToken token = default);
    Task<IEnumerable<ITCRiskType>> GetAllITCRiskType(CancellationToken token = default);
    Task<IEnumerable<JobCardType>> GetAllJobCardType(CancellationToken token = default);
    Task<IEnumerable<KeyAccountOption>> GetAllKeyAccountOption(CancellationToken token = default);
    Task<IEnumerable<OnlineType>> GetAllOnlineType(CancellationToken token = default);
    Task<IEnumerable<PaymentMethod>> GetAllPaymentMethod(CancellationToken token = default);
    Task<IEnumerable<ProductCategory>> GetAllProductCategory(CancellationToken token = default);

    Task<IEnumerable<ProductClass>> GetAllProductClass(CancellationToken token = default);

    Task<IEnumerable<ProductType>> GetAllProductType(CancellationToken token = default);

    Task<IEnumerable<Province>> GetAllProvince(CancellationToken token = default);

    Task<IEnumerable<Region>> GetAllRegion(CancellationToken token = default);

    Task<IEnumerable<RetailerType>> GetAllRetailerType(CancellationToken token = default);

    Task<IEnumerable<SalesArea>> GetAllSalesArea(CancellationToken token = default);

    Task<IEnumerable<StockTicketType>> GetAllStockTicketType(CancellationToken token = default);

    Task<IEnumerable<StoreType>> GetAllStoreType(CancellationToken token = default);

    Task<IEnumerable<TellerType>> GetAllTellerType(CancellationToken token = default);

    Task<IEnumerable<TemplateName>> GetAllTemplateName(CancellationToken token = default);

    Task<IEnumerable<TerminalType>> GetAllTerminalType(CancellationToken token = default);

    Task<IEnumerable<UOM>> GetAllUOM(CancellationToken token = default);

    Task<IEnumerable<UOMCategory>> GetAllUOMCategory(CancellationToken token = default);

    Task<IEnumerable<VATType>> GetAllVATType(CancellationToken token = default);

    Task<IEnumerable<WarehouseType>> GetAllWarehouseType(CancellationToken token = default);

    Task<IEnumerable<WHTClass>> GetAllWHTClass(CancellationToken token = default);

    Task<IEnumerable<WHTType>> GetAllWHTType(CancellationToken token = default);

    Task<IEnumerable<JobCardResolutionType1>> GetAllJobCardResolutionType1s(CancellationToken token = default);
    Task<IEnumerable<JobCardResolutionType1>> GetAllActiveJobCardResolutionType1s(CancellationToken token = default);

    Task<IEnumerable<JobCardResolutionType2>> GetAllJobCardResolutionType2s(CancellationToken token = default);
    Task<IEnumerable<JobCardResolutionType2>> GetAllActiveJobCardResolutionType2s(CancellationToken token = default);

    Task<IEnumerable<JobCardResolutionType3>> GetAllJobCardResolutionType3s(CancellationToken token = default);
    Task<IEnumerable<JobCardResolutionType3>> GetAllActiveJobCardResolutionType3s(CancellationToken token = default);

    Task<IEnumerable<CRMCaseSource>> GetAllCRMCaseSourceAsync(CancellationToken token = default);
    Task<IEnumerable<CRMCaseSource>> GetAllActiveCRMCaseSourceAsync(CancellationToken token = default);

    Task<IEnumerable<CRMCaseChannel>> GetAllCRMCaseChannelAsync(CancellationToken token = default);
    Task<IEnumerable<CRMCaseChannel>> GetAllActiveCRMCaseChannelAsync(CancellationToken token = default);

    Task<IEnumerable<CRMCaseReporterType>> GetAllCRMCaseReporterTypeAsync(CancellationToken token = default);
    Task<IEnumerable<CRMCaseReporterType>> GetAllActiveCRMCaseReporterTypeAsync(CancellationToken token = default);

    Task<CRMCaseClassificationChannelCategory> CreateCRMCaseClassificationChannelCategoryAsync(CRMCaseClassificationChannelCategory model, CancellationToken token = default);

    Task<bool> UpdateCRMCaseClassificationChannelCategoryAsync(CRMCaseClassificationChannelCategory model, CancellationToken token = default);

    Task<CRMCaseClassificationChannelCategory> GetCRMCaseClassificationChannelCategoryAsyncByChannelIdAndCategoryId(int ChannelId, int CategoryId, CancellationToken token = default);

    Task<IEnumerable<CRMCaseCategory>> GetAllActiveCaseCategoryByChannelId(int ChannelId, CancellationToken token = default);
    Task<IEnumerable<CRMCaseCategory>> GetAllCaseCategoryByChannelId(int ChannelId, CancellationToken token = default);

    Task<CRMCaseClassificationCategoryRequestType> CreateCRMCaseClassificationCategoryRequestTypeAsync(CRMCaseClassificationCategoryRequestType model, CancellationToken token = default);

    Task<bool> UpdateCRMCaseClassificationCategoryRequestTypeAsync(CRMCaseClassificationCategoryRequestType model, CancellationToken token = default);

    Task<CRMCaseClassificationCategoryRequestType> GetCRMCaseClassificationCategoryRequestTypeAsyncByCategoryIdAndRequestTypeId(int CategoryId, int RequestTypeId, CancellationToken token = default);

    Task<IEnumerable<CRMCaseRequestType>> GetAllActiveCaseRequestTypeByCategoryId(int CategoryId, CancellationToken token = default);
    Task<IEnumerable<CRMCaseRequestType>> GetAllCaseRequestTypeByCategoryId(int CategoryId, CancellationToken token = default);


    Task<CRMCaseClassificationReporterTypeChannel> CreateCRMCaseClassificationReporterTypeChannelAsync(CRMCaseClassificationReporterTypeChannel model, CancellationToken token = default);

    Task<bool> UpdateCRMCaseClassificationReporterTypeChannelAsync(CRMCaseClassificationReporterTypeChannel model, CancellationToken token = default);

    Task<CRMCaseClassificationReporterTypeChannel> GetCRMCaseClassificationReporterTypeChannelAsyncByReporterTypeIdAndChannelId(int ReporterTypeId, int ChannelId, CancellationToken token = default);

    Task<IEnumerable<CRMCaseChannel>> GetAllActiveCaseChannelByReporterTypeId(int ReporterTypeId, CancellationToken token = default);
    Task<IEnumerable<CRMCaseChannel>> GetAllCaseChannelByReporterTypeId(int ReporterTypeId, CancellationToken token = default);

    Task<CRMCaseClassification> CreateCRMCaseClassificationAsync(CRMCaseClassification model, CancellationToken token = default);

    Task<bool> UpdateCRMCaseClassificationAsync(CRMCaseClassification model, CancellationToken token = default);

    Task<CRMCaseClassification> GetCRMCaseClassificationByReporterTypeIdAndRequestTypeIdAndCategoryIdAndChannelIdAsync(int ReporterTypeId, int RequestTypeId, int CategoryId, int ChannelId, CancellationToken token = default);

    Task<IEnumerable<CRMCaseClassification>> GetCRMCaseClassificationByFilterAsync(GetCRMCaseClassificationFilter filter, CancellationToken token = default);

    Task<IEnumerable<CRMCaseCategory>> GetCRMCaseClassificationRootCausesAsync(CancellationToken token = default);

    Task<IEnumerable<CRMCaseRequestType>> GetCRMCaseClassificationShortDescriptionsAsync(CancellationToken token = default);

    Task<IEnumerable<CRMCaseChannel>> GetCRMCaseClassificationChannelsAsync(CancellationToken token = default);

    Task<IEnumerable<CRMCaseRequestType>> GetCRMCaseClassificationShortDescriptionsIncludingInternalAsync(CancellationToken token = default);

    Task<StockAuditType> GetStockAuditTypeById(int Id, CancellationToken token = default);

    Task<StockAuditType> GetStockAuditTypeByCode(string code, CancellationToken token = default);

    Task<StockAuditType> GetStockAuditTypeByDescription(string description, CancellationToken token = default);

    Task<IEnumerable<StockAuditType>> GetAllStockAuditType(CancellationToken token = default);

    Task<StockAuditStatus> GetStockAuditStatusById(int Id, CancellationToken token = default);

    Task<StockAuditStatus> GetStockAuditStatusByCode(string code, CancellationToken token = default);

    Task<StockAuditStatus> GetStockAuditStatusByDescription(string description, CancellationToken token = default);

    Task<IEnumerable<StockAuditStatus>> GetAllStockAuditStatus(CancellationToken token = default);

    Task<IEnumerable<VehicleStatus>> GetAllVehicleStatus(CancellationToken token = default);

    Task<IEnumerable<VehicleStatus>> GetAllActiveVehicleStatus(CancellationToken token = default);

    Task<VehicleStatus> GetVehicleStatusById(int Id, CancellationToken token = default);

    Task<IEnumerable<FuelType>> GetAllFuelType(CancellationToken token = default);

    Task<IEnumerable<FuelType>> GetAllActiveFuelType(CancellationToken token = default);

    Task<FuelType> GetFuelTypeById(int Id, CancellationToken token = default);

    Task<IEnumerable<FleetType>> GetAllFleetType(CancellationToken token = default);

    Task<IEnumerable<FleetType>> GetAllActiveFleetType(CancellationToken token = default);

    Task<FleetType> GetFleetTypeById(int Id, CancellationToken token = default);

}