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

    public async Task<AddressType> CreateAddressType(AddressType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.AddressTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateAddressType(AddressType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.AddressTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<BankAccountType> CreateBankAccountType(BankAccountType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.BankAccountTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateBankAccountType(BankAccountType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.BankAccountTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<CashingType> CreateCashingType(CashingType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.CashingTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateCashingType(CashingType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.CashingTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<CompanyType> CreateCompanyType(CompanyType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.CompanyTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateCompanyType(CompanyType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.CompanyTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<CRMCaseProblemType> CreateCRMCaseProblemType(CRMCaseProblemType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.CRMCaseProblemTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateCRMCaseProblemType(CRMCaseProblemType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.CRMCaseProblemTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<CRMCaseRequestType> CreateCRMCaseRequestType(CRMCaseRequestType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.CRMCaseRequestTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateCRMCaseRequestType(CRMCaseRequestType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.CRMCaseRequestTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<CRMCaseResolutionType> CreateCRMCaseResolutionType(CRMCaseResolutionType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.CRMCaseResolutionTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateCRMCaseResolutionType(CRMCaseResolutionType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.CRMCaseResolutionTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<CRMCaseServiceType> CreateCRMCaseServiceType(CRMCaseServiceType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.CRMCaseServiceTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateCRMCaseServiceType(CRMCaseServiceType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.CRMCaseServiceTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<CRMCaseType> CreateCRMCaseType(CRMCaseType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.CRMCaseTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateCRMCaseType(CRMCaseType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.CRMCaseTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<ITCRiskType> CreateITCRiskType(ITCRiskType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.ITCRiskTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateITCRiskType(ITCRiskType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.ITCRiskTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<JobCardType> CreateJobCardType(JobCardType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.JobCardTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateJobCardType(JobCardType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.JobCardTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<OnlineType> CreateOnlineType(OnlineType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.OnlineTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateOnlineType(OnlineType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.OnlineTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<RetailerType> CreateRetailerType(RetailerType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.RetailerTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateRetailerType(RetailerType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.RetailerTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<StoreType> CreateStoreType(StoreType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.StoreTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateStoreType(StoreType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.StoreTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<TellerType> CreateTellerType(TellerType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.TellerTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateTellerType(TellerType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.TellerTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<WHTType> CreateWHTType(WHTType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.WHTTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateWHTType(WHTType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.WHTTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<WHTClass> CreateWHTClass(WHTClass model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.WHTClasses.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateWHTClass(WHTClass model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.WHTClasses.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<VATType> CreateVATType(VATType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.VATTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateVATType(VATType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.VATTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<DocumentType> CreateDocumentType(DocumentType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.DocumentTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateDocumentType(DocumentType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.DocumentTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<ProductType> CreateProductType(ProductType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.ProductTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateProductType(ProductType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.ProductTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<StockTicketType> CreateStockTicketType(StockTicketType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.StockTicketTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateStockTicketType(StockTicketType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.StockTicketTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<TerminalType> CreateTerminalType(TerminalType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.TerminalTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateTerminalType(TerminalType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.TerminalTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<WarehouseType> CreateWarehouseType(WarehouseType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.WarehouseTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateWarehouseType(WarehouseType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.WarehouseTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<B2BChannel> CreateB2BChannel(B2BChannel model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.B2BChannels.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateB2BChannel(B2BChannel model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.B2BChannels.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<Currency> CreateCurrency(Currency model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.Currencies.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateCurrency(Currency model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.Currencies.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<TemplateName> CreateTemplateName(TemplateName model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.TemplateNames.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateTemplateName(TemplateName model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.TemplateNames.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<SalesArea> CreateSalesArea(SalesArea model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.SalesAreas.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateSalesArea(SalesArea model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.SalesAreas.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<District> CreateMagisterialDistrict(District model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.Districts.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateMagisterialDistrict(District model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.Districts.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<Region> CreateRegion(Region model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.Regions.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateRegion(Region model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.Regions.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<BusinessCategory> CreateBusinessCategory(BusinessCategory model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.BusinessCategories.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateBusinessCategory(BusinessCategory model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.BusinessCategories.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<Designation> CreateDesignation(Designation model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.Designations.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateDesignation(Designation model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.Designations.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<FinancialClass> CreateFinancialClass(FinancialClass model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.FinancialClasses.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateFinancialClass(FinancialClass model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.FinancialClasses.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<PaymentMethod> CreatePaymentMethod(PaymentMethod model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.PaymentMethods.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdatePaymentMethod(PaymentMethod model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.PaymentMethods.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<GroupOption> CreateGroupOption(GroupOption model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.GroupOptions.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateGroupOption(GroupOption model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.GroupOptions.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<KeyAccountOption> CreateKeyAccountOption(KeyAccountOption model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.KeyAccountOptions.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateKeyAccountOption(KeyAccountOption model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.KeyAccountOptions.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<DocumentCategory> CreateDocumentCategory(DocumentCategory model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.DocumentCategories.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateDocumentCategory(DocumentCategory model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.DocumentCategories.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<ProductCategory> CreateProductCategory(ProductCategory model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.ProductCategories.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateProductCategory(ProductCategory model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.ProductCategories.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<ProductClass> CreateProductClass(ProductClass model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.ProductClasses.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateProductClass(ProductClass model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.ProductClasses.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<Province> CreateProvince(Province model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.Provinces.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateProvince(Province model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.Provinces.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<Country> CreateCountry(Country model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.Countries.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateCountry(Country model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.Countries.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<UOM> CreateUOM(UOM model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.UOMs.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateUOM(UOM model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.UOMs.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<UOMCategory> CreateUOMCategory(UOMCategory model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.UOMCategories.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateUOMCategory(UOMCategory model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.UOMCategories.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<ApprovalType> CreateApprovalType(ApprovalType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.ApprovalTypes.AddAsync(model);
                await _context.SaveChangesAsync();
                await trans.CommitAsync(token);
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateApprovalType(ApprovalType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.ApprovalTypes.Update(model);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }
}
