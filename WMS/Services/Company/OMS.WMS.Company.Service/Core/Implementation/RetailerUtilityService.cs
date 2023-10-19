namespace OMS.WMS.Company.Service.Core.Implementation;

public class RetailerUtilityService : IRetailerUtilityService
{
    private readonly IRepositoryService<FinancialClass> _repositoryFinancialClass;
    private readonly IRepositoryService<PaymentMethod> _repositoryPaymentMethod;
    private readonly IRepositoryService<RetailerType> _repositoryRetailerType;
    private readonly IRepositoryService<StoreType> _repositoryStoreType;
    private readonly IRepositoryService<TerminalType> _repositoryTerminalType;
    public RetailerUtilityService(IRepositoryService<FinancialClass> repositoryFinancialClass,
        IRepositoryService<PaymentMethod> repositoryPaymentMethod, IRepositoryService<RetailerType> repositoryRetailerType,
        IRepositoryService<StoreType> repositoryStoreType, IRepositoryService<TerminalType> repositoryTerminalType)
    {
        _repositoryFinancialClass = repositoryFinancialClass;
        _repositoryPaymentMethod = repositoryPaymentMethod;
        _repositoryRetailerType = repositoryRetailerType;
        _repositoryStoreType = repositoryStoreType;
        _repositoryTerminalType = repositoryTerminalType;
    }
    public async Task<IEnumerable<FinancialClass>> GetFinancialClasses()
        => await _repositoryFinancialClass.GetAllAsync(x => x.IsActive);

    public async Task<IEnumerable<PaymentMethod>> GetPaymentMethods()
        => await _repositoryPaymentMethod.GetAllAsync(x => x.IsActive);

    public async Task<IEnumerable<RetailerType>> GetRetailerTypes()
        => await _repositoryRetailerType.GetAllAsync(x => x.IsActive);

    public async Task<IEnumerable<StoreType>> GetStoreTypes()
        => await _repositoryStoreType.GetAllAsync(x => x.IsActive);

    public async Task<IEnumerable<TerminalType>> GetTerminalTypes()
        => await _repositoryTerminalType.GetAllAsync(x => x.IsActive);
}
