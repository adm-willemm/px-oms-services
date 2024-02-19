using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class RetailerUtilityService : IRetailerUtilityService
{
    private readonly OMSWMSDbContext _context;
    public RetailerUtilityService(OMSWMSDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<FinancialClass>> GetFinancialClasses()
        => await _context.FinancialClasses.Where(e => e.IsActive).ToListAsync();
    public async Task<IEnumerable<CommissionClass>> GetCommissionClasses()
        => await _context.CommissionClasses.Where(e => e.IsActive).ToListAsync();
    public async Task<IEnumerable<PaymentMethod>> GetPaymentMethods()
        => await _context.PaymentMethods.Where(e => e.IsActive).ToListAsync();
    public async Task<IEnumerable<RetailerType>> GetRetailerTypes()
        => await _context.RetailerTypes.Where(e => e.IsActive).ToListAsync();
    public async Task<IEnumerable<StoreType>> GetStoreTypes()
        => await _context.StoreTypes.Where(e => e.IsActive).ToListAsync();
    public async Task<IEnumerable<TerminalType>> GetTerminalTypes()
        => await _context.TerminalTypes.Where(e => e.IsActive).ToListAsync();
    public async Task<IEnumerable<TellerType>> GetTellerTypes()
        => await _context.TellerTypes.Where(e => e.IsActive).ToListAsync();
}
