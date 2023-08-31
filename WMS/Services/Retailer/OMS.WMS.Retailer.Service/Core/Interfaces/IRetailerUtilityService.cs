namespace OMS.WMS.Retailer.Service.Core.Interfaces;

public interface IRetailerUtilityService
{
    Task<IEnumerable<RetailerType>> GetRetailerTypes();
    Task<IEnumerable<StoreType>> GetStoreTypes();
    Task<IEnumerable<PaymentMethod>> GetPaymentMethods();
    Task<IEnumerable<FinancialClass>> GetFinancialClasses();
}