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
}