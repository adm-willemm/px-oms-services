using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using System.Linq.Expressions;
using System.Threading.Channels;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class RetailerUtilityService : IRetailerUtilityService
{
    private readonly OMSWMSDbContext _context;
    private readonly IRepositoryService<CRMCaseClassification> _crmCaseClassificationRepository;
    public RetailerUtilityService(OMSWMSDbContext context, IRepositoryService<CRMCaseClassification> crmCaseClassificationRepository)
    {
        _context = context;
        _crmCaseClassificationRepository = crmCaseClassificationRepository;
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

    public async Task<AddressType> GetAddressTypeById(int Id, CancellationToken token = default)
    {
        return await _context.AddressTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<AddressType> GetAddressTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.AddressTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<AddressType> GetAddressTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.AddressTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }
    public async Task<BankAccountType> GetBankAccountTypeById(int Id, CancellationToken token = default)
    {
        return await _context.BankAccountTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<CashingType> GetCashingTypeById(int Id, CancellationToken token = default)
    {
        return await _context.CashingTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<CompanyType> GetCompanyTypeById(int Id, CancellationToken token = default)
    {
        return await _context.CompanyTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<CRMCaseProblemType> GetCRMCaseProblemTypeById(int Id, CancellationToken token = default)
    {
        return await _context.CRMCaseProblemTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<CRMCaseRequestType> GetCRMCaseRequestTypeById(int Id, CancellationToken token = default)
    {
        return await _context.CRMCaseRequestTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<CRMCaseResolutionType> GetCRMCaseResolutionTypeById(int Id, CancellationToken token = default)
    {
        return await _context.CRMCaseResolutionTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<CRMCaseServiceType> GetCRMCaseServiceTypeById(int Id, CancellationToken token = default)
    {
        return await _context.CRMCaseServiceTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<CRMCaseType> GetCRMCaseTypeById(int Id, CancellationToken token = default)
    {
        return await _context.CRMCaseTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<ITCRiskType> GetITCRiskTypeById(int Id, CancellationToken token = default)
    {
        return await _context.ITCRiskTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<JobCardType> GetJobCardTypeById(int Id, CancellationToken token = default)
    {
        return await _context.JobCardTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<OnlineType> GetOnlineTypeById(int Id, CancellationToken token = default)
    {
        return await _context.OnlineTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<RetailerType> GetRetailerTypeById(int Id, CancellationToken token = default)
    {
        return await _context.RetailerTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<StoreType> GetStoreTypeById(int Id, CancellationToken token = default)
    {
        return await _context.StoreTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<TellerType> GetTellerTypeById(int Id, CancellationToken token = default)
    {
        return await _context.TellerTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<WHTType> GetWHTTypeById(int Id, CancellationToken token = default)
    {
        return await _context.WHTTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<WHTClass> GetWHTClassById(int Id, CancellationToken token = default)
    {
        return await _context.WHTClasses.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<VATType> GetVATTypeById(int Id, CancellationToken token = default)
    {
        return await _context.VATTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<DocumentType> GetDocumentTypeById(int Id, CancellationToken token = default)
    {
        return await _context.DocumentTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<ProductType> GetProductTypeById(int Id, CancellationToken token = default)
    {
        return await _context.ProductTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<StockTicketType> GetStockTicketTypeById(int Id, CancellationToken token = default)
    {
        return await _context.StockTicketTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<TerminalType> GetTerminalTypeById(int Id, CancellationToken token = default)
    {
        return await _context.TerminalTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<WarehouseType> GetWarehouseTypeById(int Id, CancellationToken token = default)
    {
        return await _context.WarehouseTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<B2BChannel> GetB2BChannelById(int Id, CancellationToken token = default)
    {
        return await _context.B2BChannels.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<Currency> GetCurrencyById(int Id, CancellationToken token = default)
    {
        return await _context.Currencies.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<TemplateName> GetTemplateNameById(int Id, CancellationToken token = default)
    {
        return await _context.TemplateNames.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<SalesArea> GetSalesAreaById(int Id, CancellationToken token = default)
    {
        return await _context.SalesAreas.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<District> GetMagisterialDistrictById(int Id, CancellationToken token = default)
    {
        return await _context.Districts.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<Region> GetRegionById(Guid Id, CancellationToken token = default)
    {
        return await _context.Regions.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<BusinessCategory> GetBusinessCategoryById(int Id, CancellationToken token = default)
    {
        return await _context.BusinessCategories.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<Designation> GetDesignationById(int Id, CancellationToken token = default)
    {
        return await _context.Designations.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<FinancialClass> GetFinancialClassById(int Id, CancellationToken token = default)
    {
        return await _context.FinancialClasses.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<PaymentMethod> GetPaymentMethodById(int Id, CancellationToken token = default)
    {
        return await _context.PaymentMethods.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<GroupOption> GetGroupOptionById(int Id, CancellationToken token = default)
    {
        return await _context.GroupOptions.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<KeyAccountOption> GetKeyAccountOptionById(int Id, CancellationToken token = default)
    {
        return await _context.KeyAccountOptions.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<DocumentCategory> GetDocumentCategoryById(int Id, CancellationToken token = default)
    {
        return await _context.DocumentCategories.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<ProductCategory> GetProductCategoryById(int Id, CancellationToken token = default)
    {
        return await _context.ProductCategories.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<ProductClass> GetProductClassById(int Id, CancellationToken token = default)
    {
        return await _context.ProductClasses.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<Province> GetProvinceById(int Id, CancellationToken token = default)
    {
        return await _context.Provinces.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<Country> GetCountryById(int Id, CancellationToken token = default)
    {
        return await _context.Countries.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<UOM> GetUOMById(int Id, CancellationToken token = default)
    {
        return await _context.UOMs.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<UOMCategory> GetUOMCategoryById(int Id, CancellationToken token = default)
    {
        return await _context.UOMCategories.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<ApprovalType> GetApprovalTypeById(int Id, CancellationToken token = default)
    {
        return await _context.ApprovalTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<CommissionClass> CreateCommissionClass(CommissionClass model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.CommissionClasses.AddAsync(model);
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

    public async Task<bool> UpdateCommissionClass(CommissionClass model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.CommissionClasses.Update(model);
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

    public async Task<CommissionClass> GetCommissionClassById(int Id, CancellationToken token = default)
    {
        return await _context.CommissionClasses.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<BankAccountType> GetBankAccountTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.BankAccountTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<BankAccountType> GetBankAccountTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.BankAccountTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<CashingType> GetCashingTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.CashingTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<CashingType> GetCashingTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.CashingTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<CompanyType> GetCompanyTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.CompanyTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<CompanyType> GetCompanyTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.CompanyTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<CRMCaseProblemType> GetCRMCaseProblemTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.CRMCaseProblemTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<CRMCaseProblemType> GetCRMCaseProblemTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.CRMCaseProblemTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<CRMCaseRequestType> GetCRMCaseRequestTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.CRMCaseRequestTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<CRMCaseRequestType> GetCRMCaseRequestTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.CRMCaseRequestTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<CRMCaseResolutionType> GetCRMCaseResolutionTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.CRMCaseResolutionTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<CRMCaseResolutionType> GetCRMCaseResolutionTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.CRMCaseResolutionTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<CRMCaseServiceType> GetCRMCaseServiceTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.CRMCaseServiceTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<CRMCaseServiceType> GetCRMCaseServiceTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.CRMCaseServiceTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<CRMCaseType> GetCRMCaseTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.CRMCaseTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<CRMCaseType> GetCRMCaseTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.CRMCaseTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<ITCRiskType> GetITCRiskTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.ITCRiskTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<ITCRiskType> GetITCRiskTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.ITCRiskTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<JobCardType> GetJobCardTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.JobCardTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<JobCardType> GetJobCardTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.JobCardTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<OnlineType> GetOnlineTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.OnlineTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<OnlineType> GetOnlineTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.OnlineTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<RetailerType> GetRetailerTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.RetailerTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<RetailerType> GetRetailerTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.RetailerTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<StoreType> GetStoreTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.StoreTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<StoreType> GetStoreTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.StoreTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<TellerType> GetTellerTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.TellerTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<TellerType> GetTellerTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.TellerTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<WHTType> GetWHTTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.WHTTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<WHTType> GetWHTTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.WHTTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<WHTClass> GetWHTClassByCode(string code, CancellationToken token = default)
    {
        return await _context.WHTClasses.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<WHTClass> GetWHTClassByDescription(string description, CancellationToken token = default)
    {
        return await _context.WHTClasses.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<VATType> GetVATTypeByName(string name, CancellationToken token = default)
    {
        return await _context.VATTypes.AsNoTracking().Where(c => c.Name == name).FirstOrDefaultAsync();
    }

    public async Task<VATType> GetVATTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.VATTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<DocumentType> GetDocumentTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.DocumentTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<DocumentType> GetDocumentTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.DocumentTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<ProductType> GetProductTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.ProductTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<ProductType> GetProductTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.ProductTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<StockTicketType> GetStockTicketTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.StockTicketTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<StockTicketType> GetStockTicketTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.StockTicketTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<TerminalType> GetTerminalTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.TerminalTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<TerminalType> GetTerminalTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.TerminalTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<WarehouseType> GetWarehouseTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.WarehouseTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<WarehouseType> GetWarehouseTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.WarehouseTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<B2BChannel> GetB2BChannelByCode(string code, CancellationToken token = default)
    {
        return await _context.B2BChannels.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<B2BChannel> GetB2BChannelByDescription(string description, CancellationToken token = default)
    {
        return await _context.B2BChannels.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<Currency> GetCurrencyByCode(string code, CancellationToken token = default)
    {
        return await _context.Currencies.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<Currency> GetCurrencyByDescription(string description, CancellationToken token = default)
    {
        return await _context.Currencies.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<TemplateName> GetTemplateNameByCode(string code, CancellationToken token = default)
    {
        return await _context.TemplateNames.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<TemplateName> GetTemplateNameByDescription(string description, CancellationToken token = default)
    {
        return await _context.TemplateNames.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<SalesArea> GetSalesAreaByCode(string code, CancellationToken token = default)
    {
        return await _context.SalesAreas.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<SalesArea> GetSalesAreaByDescription(string description, CancellationToken token = default)
    {
        return await _context.SalesAreas.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<District> GetMagisterialDistrictByCode(string code, CancellationToken token = default)
    {
        return await _context.Districts.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<District> GettMagisterialDistrictByDescription(string description, CancellationToken token = default)
    {
        return await _context.Districts.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<Region> GetRegionByCode(string code, CancellationToken token = default)
    {
        return await _context.Regions.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<Region> GetRegionByDescription(string description, CancellationToken token = default)
    {
        return await _context.Regions.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<BusinessCategory> GetBusinessCategoryByCode(string code, CancellationToken token = default)
    {
        return await _context.BusinessCategories.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<BusinessCategory> GetBusinessCategoryByDescription(string description, CancellationToken token = default)
    {
        return await _context.BusinessCategories.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<Designation> GetDesignationByCode(string code, CancellationToken token = default)
    {
        return await _context.Designations.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<Designation> GetDesignationByDescription(string description, CancellationToken token = default)
    {
        return await _context.Designations.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<FinancialClass> GetFinancialClassByCode(string code, CancellationToken token = default)
    {
        return await _context.FinancialClasses.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<FinancialClass> GetFinancialClassByDescription(string description, CancellationToken token = default)
    {
        return await _context.FinancialClasses.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<PaymentMethod> GetPaymentMethodByCode(string code, CancellationToken token = default)
    {
        return await _context.PaymentMethods.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<PaymentMethod> GetPaymentMethodByDescription(string description, CancellationToken token = default)
    {
        return await _context.PaymentMethods.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<GroupOption> GetGroupOptionByCode(string code, CancellationToken token = default)
    {
        return await _context.GroupOptions.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<GroupOption> GetGroupOptionByDescription(string description, CancellationToken token = default)
    {
        return await _context.GroupOptions.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<KeyAccountOption> GetKeyAccountOptionByCode(string code, CancellationToken token = default)
    {
        return await _context.KeyAccountOptions.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<KeyAccountOption> GetKeyAccountOptionByDescription(string description, CancellationToken token = default)
    {
        return await _context.KeyAccountOptions.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<DocumentCategory> GetDocumentCategoryByCode(string code, CancellationToken token = default)
    {
        return await _context.DocumentCategories.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<DocumentCategory> GetDocumentCategoryByDescription(string description, CancellationToken token = default)
    {
        return await _context.DocumentCategories.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<ProductCategory> GetProductCategoryByCode(string code, CancellationToken token = default)
    {
        return await _context.ProductCategories.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<ProductCategory> GetProductCategoryByDescription(string description, CancellationToken token = default)
    {
        return await _context.ProductCategories.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<ProductClass> GetProductClassByCode(string code, CancellationToken token = default)
    {
        return await _context.ProductClasses.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<ProductClass> GetProductClassByDescription(string description, CancellationToken token = default)
    {
        return await _context.ProductClasses.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<Province> GetProvinceByCode(string code, CancellationToken token = default)
    {
        return await _context.Provinces.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<Province> GetProvinceByDescription(string description, CancellationToken token = default)
    {
        return await _context.Provinces.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<Country> GetCountryByCode(string code, CancellationToken token = default)
    {
        return await _context.Countries.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<Country> GetCountryByDescription(string description, CancellationToken token = default)
    {
        return await _context.Countries.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<UOM> GetUOMByCode(string code, CancellationToken token = default)
    {
        return await _context.UOMs.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<UOM> GetUOMByDescription(string description, CancellationToken token = default)
    {
        return await _context.UOMs.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<UOMCategory> GetUOMCategoryByCode(string code, CancellationToken token = default)
    {
        return await _context.UOMCategories.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<UOMCategory> GetUOMCategoryByDescription(string description, CancellationToken token = default)
    {
        return await _context.UOMCategories.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<ApprovalType> GetApprovalTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.ApprovalTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<ApprovalType> GetApprovalTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.ApprovalTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<CommissionClass> GetCommissionClassByCode(string code, CancellationToken token = default)
    {
        return await _context.CommissionClasses.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<CommissionClass> GetCommissionClassByDescription(string description, CancellationToken token = default)
    {
        return await _context.CommissionClasses.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<AddressType>> GetAllAddressType(CancellationToken token = default)
    {
        return await _context.AddressTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<ApprovalType>> GetAllApprovalType(CancellationToken token = default)
    {
        return await _context.ApprovalTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<B2BChannel>> GetAllB2BChannel(CancellationToken token = default)
    {
        return await _context.B2BChannels.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<BankAccountType>> GetAllBankAccountType(CancellationToken token = default)
    {
        return await _context.BankAccountTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<BusinessCategory>> GetAllBusinessCategory(CancellationToken token = default)
    {
        return await _context.BusinessCategories.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<CashingType>> GetAllCashingType(CancellationToken token = default)
    {
        return await _context.CashingTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<CommissionClass>> GetAllCommissionClass(CancellationToken token = default)
    {
        return await _context.CommissionClasses.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<CompanyType>> GetAllCompanyType(CancellationToken token = default)
    {
        return await _context.CompanyTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<Country>> GetAllCountry(CancellationToken token = default)
    {
        return await _context.Countries.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<CRMCaseProblemType>> GetAllCRMCaseProblemType(CancellationToken token = default)
    {
        return await _context.CRMCaseProblemTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<CRMCaseRequestType>> GetAllCRMCaseRequestType(CancellationToken token = default)
    {
        return await _context.CRMCaseRequestTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<CRMCaseResolutionType>> GetAllCRMCaseResolutionType(CancellationToken token = default)
    {
        return await _context.CRMCaseResolutionTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<CRMCaseServiceType>> GetAllCRMCaseServiceType(CancellationToken token = default)
    {
        return await _context.CRMCaseServiceTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<CRMCaseType>> GetAllCRMCaseType(CancellationToken token = default)
    {
        return await _context.CRMCaseTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<Currency>> GetAllCurrency(CancellationToken token = default)
    {
        return await _context.Currencies.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<Designation>> GetAllDesignation(CancellationToken token = default)
    {
        return await _context.Designations.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<District>> GetAllDistrict(CancellationToken token = default)
    {
        return await _context.Districts.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<DocumentCategory>> GetAllDocumentCategory(CancellationToken token = default)
    {
        return await _context.DocumentCategories.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<DocumentType>> GetAllDocumentType(CancellationToken token = default)
    {
        return await _context.DocumentTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<FinancialClass>> GetAllFinancialClass(CancellationToken token = default)
    {
        return await _context.FinancialClasses.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<GroupOption>> GetAllGroupOption(CancellationToken token = default)
    {
        return await _context.GroupOptions.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<ITCRiskType>> GetAllITCRiskType(CancellationToken token = default)
    {
        return await _context.ITCRiskTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<JobCardType>> GetAllJobCardType(CancellationToken token = default)
    {
        return await _context.JobCardTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<KeyAccountOption>> GetAllKeyAccountOption(CancellationToken token = default)
    {
        return await _context.KeyAccountOptions.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<OnlineType>> GetAllOnlineType(CancellationToken token = default)
    {
        return await _context.OnlineTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<PaymentMethod>> GetAllPaymentMethod(CancellationToken token = default)
    {
        return await _context.PaymentMethods.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<ProductCategory>> GetAllProductCategory(CancellationToken token = default)
    {
        return await _context.ProductCategories.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<ProductClass>> GetAllProductClass(CancellationToken token = default)
    {
        return await _context.ProductClasses.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<ProductType>> GetAllProductType(CancellationToken token = default)
    {
        return await _context.ProductTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<Province>> GetAllProvince(CancellationToken token = default)
    {
        return await _context.Provinces.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<Region>> GetAllRegion(CancellationToken token = default)
    {
        return await _context.Regions.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<RetailerType>> GetAllRetailerType(CancellationToken token = default)
    {
        return await _context.RetailerTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<SalesArea>> GetAllSalesArea(CancellationToken token = default)
    {
        return await _context.SalesAreas.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<StockTicketType>> GetAllStockTicketType(CancellationToken token = default)
    {
        return await _context.StockTicketTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<StoreType>> GetAllStoreType(CancellationToken token = default)
    {
        return await _context.StoreTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<TellerType>> GetAllTellerType(CancellationToken token = default)
    {
        return await _context.TellerTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<TemplateName>> GetAllTemplateName(CancellationToken token = default)
    {
        return await _context.TemplateNames.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<TerminalType>> GetAllTerminalType(CancellationToken token = default)
    {
        return await _context.TerminalTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<UOM>> GetAllUOM(CancellationToken token = default)
    {
        return await _context.UOMs.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<UOMCategory>> GetAllUOMCategory(CancellationToken token = default)
    {
        return await _context.UOMCategories.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<VATType>> GetAllVATType(CancellationToken token = default)
    {
        return await _context.VATTypes.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<IEnumerable<WarehouseType>> GetAllWarehouseType(CancellationToken token = default)
    {
        return await _context.WarehouseTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<WHTClass>> GetAllWHTClass(CancellationToken token = default)
    {
        return await _context.WHTClasses.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<WHTType>> GetAllWHTType(CancellationToken token = default)
    {
        return await _context.WHTTypes.AsNoTracking().OrderBy(c => c.Description).ToListAsync();
    }

    public async Task<IEnumerable<JobCardResolutionType1>> GetAllJobCardResolutionType1s(CancellationToken token = default)
    {
        return await _context.JobCardResolutionType1s.AsNoTracking().OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<IEnumerable<JobCardResolutionType1>> GetAllActiveJobCardResolutionType1s(CancellationToken token = default)
    {
        return await _context.JobCardResolutionType1s.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<IEnumerable<JobCardResolutionType2>> GetAllJobCardResolutionType2s(CancellationToken token = default)
    {
        return await _context.JobCardResolutionType2s.AsNoTracking().OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<IEnumerable<JobCardResolutionType2>> GetAllActiveJobCardResolutionType2s(CancellationToken token = default)
    {
        return await _context.JobCardResolutionType2s.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<IEnumerable<JobCardResolutionType3>> GetAllJobCardResolutionType3s(CancellationToken token = default)
    {
        return await _context.JobCardResolutionType3s.AsNoTracking().OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<IEnumerable<JobCardResolutionType3>> GetAllActiveJobCardResolutionType3s(CancellationToken token = default)
    {
        return await _context.JobCardResolutionType3s.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<IEnumerable<CRMCaseSource>> GetAllCRMCaseSourceAsync(CancellationToken token = default)
    {
        return await _context.CRMCaseSources.AsNoTracking().OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<IEnumerable<CRMCaseSource>> GetAllActiveCRMCaseSourceAsync(CancellationToken token = default)
    {
        return await _context.CRMCaseSources.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<IEnumerable<CRMCaseChannel>> GetAllCRMCaseChannelAsync(CancellationToken token = default)
    {
        return await _context.CRMCaseChannels.AsNoTracking().OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<IEnumerable<CRMCaseChannel>> GetAllActiveCRMCaseChannelAsync(CancellationToken token = default)
    {
        return await _context.CRMCaseChannels.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<IEnumerable<CRMCaseReporterType>> GetAllCRMCaseReporterTypeAsync(CancellationToken token = default)
    {
        return await _context.CRMCaseReporterTypes.AsNoTracking().OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<IEnumerable<CRMCaseReporterType>> GetAllActiveCRMCaseReporterTypeAsync(CancellationToken token = default)
    {
        return await _context.CRMCaseReporterTypes.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<CRMCaseClassificationChannelCategory> CreateCRMCaseClassificationChannelCategoryAsync(CRMCaseClassificationChannelCategory model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.CRMCaseClassificationChannelCategories.AddAsync(model);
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

    public async Task<bool> UpdateCRMCaseClassificationChannelCategoryAsync(CRMCaseClassificationChannelCategory model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.CRMCaseClassificationChannelCategories.Update(model);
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

    public async Task<CRMCaseClassificationChannelCategory> GetCRMCaseClassificationChannelCategoryAsyncByChannelIdAndCategoryId(int ChannelId, int CategoryId, CancellationToken token = default)
    {
        return await _context.CRMCaseClassificationChannelCategories.AsNoTracking().Where(c => c.ChannelId == ChannelId && c.CaseCategoryId == CategoryId).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<CRMCaseCategory>> GetAllActiveCaseCategoryByChannelId(int ChannelId, CancellationToken token = default)
    {
        return await _context.CRMCaseClassificationChannelCategories.AsNoTracking().Where(c => c.IsActive && c.ChannelId == ChannelId).Select(c => c.CaseCategory).OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<IEnumerable<CRMCaseCategory>> GetAllCaseCategoryByChannelId(int ChannelId, CancellationToken token = default)
    {
        return await _context.CRMCaseClassificationChannelCategories.AsNoTracking().Where(c => c.ChannelId == ChannelId).Select(c => c.CaseCategory).OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<CRMCaseClassificationCategoryRequestType> CreateCRMCaseClassificationCategoryRequestTypeAsync(CRMCaseClassificationCategoryRequestType model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.CRMCaseClassificationCategoryRequestTypes.AddAsync(model);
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

    public async Task<bool> UpdateCRMCaseClassificationCategoryRequestTypeAsync(CRMCaseClassificationCategoryRequestType model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.CRMCaseClassificationCategoryRequestTypes.Update(model);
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

    public async Task<CRMCaseClassificationCategoryRequestType> GetCRMCaseClassificationCategoryRequestTypeAsyncByCategoryIdAndRequestTypeId(int CategoryId, int RequestTypeId, CancellationToken token = default)
    {
        return await _context.CRMCaseClassificationCategoryRequestTypes.AsNoTracking().Where(c => c.CaseCategoryId == CategoryId && c.CaseRequestTypeId == RequestTypeId).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<CRMCaseRequestType>> GetAllActiveCaseRequestTypeByCategoryId(int CategoryId, CancellationToken token = default)
    {
        return await _context.CRMCaseClassificationCategoryRequestTypes.AsNoTracking().Where(c => c.IsActive && c.CaseCategoryId == CategoryId).Select(c => c.CaseRequestType).OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<IEnumerable<CRMCaseRequestType>> GetAllCaseRequestTypeByCategoryId(int CategoryId, CancellationToken token = default)
    {
        return await _context.CRMCaseClassificationCategoryRequestTypes.AsNoTracking().Where(c => c.CaseCategoryId == CategoryId).Select(c => c.CaseRequestType).OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<CRMCaseClassificationReporterTypeChannel> CreateCRMCaseClassificationReporterTypeChannelAsync(CRMCaseClassificationReporterTypeChannel model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.CRMCaseClassificationReporterTypeChannels.AddAsync(model);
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

    public async Task<bool> UpdateCRMCaseClassificationReporterTypeChannelAsync(CRMCaseClassificationReporterTypeChannel model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.CRMCaseClassificationReporterTypeChannels.Update(model);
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

    public async Task<CRMCaseClassificationReporterTypeChannel> GetCRMCaseClassificationReporterTypeChannelAsyncByReporterTypeIdAndChannelId(int ReporterTypeId, int ChannelId, CancellationToken token = default)
    {
        return await _context.CRMCaseClassificationReporterTypeChannels.AsNoTracking().Where(c => c.ReporterTypeId == ReporterTypeId && c.ChannelId == ChannelId).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<CRMCaseChannel>> GetAllActiveCaseChannelByReporterTypeId(int ReporterTypeId, CancellationToken token = default)
    {
        return await _context.CRMCaseClassificationReporterTypeChannels.AsNoTracking().Where(c => c.IsActive && c.ReporterTypeId == ReporterTypeId).Select(c => c.Channel).OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<IEnumerable<CRMCaseChannel>> GetAllCaseChannelByReporterTypeId(int ReporterTypeId, CancellationToken token = default)
    {
        return await _context.CRMCaseClassificationReporterTypeChannels.AsNoTracking().Where(c => c.ReporterTypeId == ReporterTypeId).Select(c => c.Channel).OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<IEnumerable<CRMCaseClassification>> GetCRMCaseClassificationByFilterAsync(GetCRMCaseClassificationFilter filter, CancellationToken token = default)
    {
        if (filter == null)
            return null;

        Expression<Func<CRMCaseClassification, bool>> query_filter = BuildFilterParams(filter);
        return await _crmCaseClassificationRepository.GetAsync(query_filter, includeFunc: query => query.Include(c => c.CaseReporterType).Include(c => c.CaseCategory).Include(c => c.CaseChannel).Include(c => c.CaseRequestType));
    }

    private static Expression<Func<CRMCaseClassification, bool>> BuildFilterParams(GetCRMCaseClassificationFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<CRMCaseClassification, bool>> predicate = e => true;

        if (filter.ReporterTypeId.HasValue && filter.ReporterTypeId >= 0)
        {
            predicate = predicate.And(e => e.CaseReporterTypeId == filter.ReporterTypeId.Value);
        }

        if (filter.CategoryId.HasValue && filter.CategoryId >= 0)
        {
            predicate = predicate.And(e => e.CaseCategoryId == filter.CategoryId.Value);
        }

        if (filter.RequestTypeId.HasValue && filter.RequestTypeId >= 0)
        {
            predicate = predicate.And(e => e.CaseRequestTypeId == filter.RequestTypeId.Value);
        }

        if (filter.ChannelId.HasValue && filter.ChannelId >= 0)
        {
            predicate = predicate.And(e => e.CaseChannelId == filter.ChannelId.Value);
        }

        return predicate;
    }

    public async Task<CRMCaseClassification> CreateCRMCaseClassificationAsync(CRMCaseClassification model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.CRMCaseClassifications.AddAsync(model);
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

    public async Task<bool> UpdateCRMCaseClassificationAsync(CRMCaseClassification model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.CRMCaseClassifications.Update(model);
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

    public async Task<CRMCaseClassification> GetCRMCaseClassificationByReporterTypeIdAndRequestTypeIdAndCategoryIdAndChannelIdAsync(int ReporterTypeId, int RequestTypeId, int CategoryId, int ChannelId, CancellationToken token = default)
    {
        return await _context.CRMCaseClassifications.AsNoTracking().Where(c => c.CaseReporterTypeId == ReporterTypeId && c.CaseCategoryId == CategoryId && c.CaseRequestTypeId == RequestTypeId && c.CaseChannelId == ChannelId).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<CRMCaseCategory>> GetCRMCaseClassificationRootCausesAsync(CancellationToken token = default)
    {
        var rootCauses = await (from cc in _context.CRMCaseClassifications.Include(c => c.CaseCategory)

                            select new CRMCaseCategory
                            {
                                 Id = cc.CaseCategory.Id,
                                 Code = cc.CaseCategory.Code,
                                 Description = cc.CaseCategory.Description,
                                 SortId = cc.CaseCategory.SortId,
                                 IsActive = cc.CaseCategory.IsActive,
                                 Created = cc.CaseCategory.Created,
                                 CreatedBy = cc.CaseCategory.CreatedBy,
                                 Modified = cc.CaseCategory.Modified,
                                 ChannelId = cc.CaseCategory.ChannelId
                            }).Distinct().OrderBy(c => c.SortId).ToListAsync();

        return rootCauses;
    }

    public async Task<IEnumerable<CRMCaseRequestType>> GetCRMCaseClassificationShortDescriptionsAsync(CancellationToken token = default)
    {
        var shortDescriptions = await (from cc in _context.CRMCaseClassifications.Include(c => c.CaseRequestType)
                                select new CRMCaseRequestType
                                {
                                    Id = cc.CaseRequestType.Id,
                                    Code = cc.CaseRequestType.Code,
                                    Description = cc.CaseRequestType.Description,
                                    SortId = cc.CaseRequestType.SortId,
                                    IsActive = cc.CaseRequestType.IsActive,
                                    Created = cc.CaseRequestType.Created,
                                    CreatedBy = cc.CaseRequestType.CreatedBy,
                                    Modified = cc.CaseRequestType.Modified,
                                    CreateJobCard = cc.CaseRequestType.CreateJobCard,
                                    JobCardTypeId = cc.CaseRequestType.JobCardTypeId
                                }).Distinct().OrderBy(c => c.SortId).ToListAsync();

        return shortDescriptions;
    }

    public async Task<IEnumerable<CRMCaseChannel>> GetCRMCaseClassificationChannelsAsync(CancellationToken token = default)
    {
        var channels = await (from cc in _context.CRMCaseClassifications.Include(c => c.CaseChannel)

                                       select new CRMCaseChannel
                                       {
                                           Id = cc.CaseChannel.Id,
                                           Code = cc.CaseChannel.Code,
                                           Description = cc.CaseChannel.Description,
                                           SortId = cc.CaseChannel.SortId,
                                           ViewTemplate = cc.CaseChannel.ViewTemplate,
                                           IsActive = cc.CaseChannel.IsActive,
                                           Created = cc.CaseChannel.Created,
                                           CreatedBy = cc.CaseChannel.CreatedBy,
                                           Modified = cc.CaseChannel.Modified,
                                           DefaultCRMTeamId = cc.CaseChannel.DefaultCRMTeamId
                                       }).Distinct().OrderBy(c => c.SortId).ToListAsync();

        return channels;
    }

    public async Task<IEnumerable<CRMCaseRequestType>> GetCRMCaseClassificationShortDescriptionsIncludingInternalAsync(CancellationToken token = default)
    {
        var internalShortDescriptions = await _context.CRMCaseRequestTypes.Where(c => c.Internal).OrderBy(c => c.SortId).ToListAsync();

        var shortDescriptionsClassification = await (from cc in _context.CRMCaseClassifications.Include(c => c.CaseRequestType)
                                       select new CRMCaseRequestType
                                       {
                                           Id = cc.CaseRequestType.Id,
                                           Code = cc.CaseRequestType.Code,
                                           Description = cc.CaseRequestType.Description,
                                           SortId = cc.CaseRequestType.SortId,
                                           IsActive = cc.CaseRequestType.IsActive,
                                           Created = cc.CaseRequestType.Created,
                                           CreatedBy = cc.CaseRequestType.CreatedBy,
                                           Modified = cc.CaseRequestType.Modified,
                                           CreateJobCard = cc.CaseRequestType.CreateJobCard,
                                           JobCardTypeId = cc.CaseRequestType.JobCardTypeId
                                       }).Distinct().OrderBy(c => c.SortId).ToListAsync();


        var shortDescriptions = internalShortDescriptions.ToList().Union(shortDescriptionsClassification.ToList()).ToList();

        return shortDescriptions;
    }

    public async Task<StockAuditType> GetStockAuditTypeById(int Id, CancellationToken token = default)
    {
        return await _context.StockAuditTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<StockAuditType> GetStockAuditTypeByCode(string code, CancellationToken token = default)
    {
        return await _context.StockAuditTypes.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<StockAuditType> GetStockAuditTypeByDescription(string description, CancellationToken token = default)
    {
        return await _context.StockAuditTypes.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<StockAuditType>> GetAllStockAuditType(CancellationToken token = default)
    {
        return await _context.StockAuditTypes.AsNoTracking().OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<StockAuditStatus> GetStockAuditStatusById(int Id, CancellationToken token = default)
    {
        return await _context.StockAuditStatuses.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<StockAuditStatus> GetStockAuditStatusByCode(string code, CancellationToken token = default)
    {
        return await _context.StockAuditStatuses.AsNoTracking().Where(c => c.Code == code).FirstOrDefaultAsync();
    }

    public async Task<StockAuditStatus> GetStockAuditStatusByDescription(string description, CancellationToken token = default)
    {
        return await _context.StockAuditStatuses.AsNoTracking().Where(c => c.Description == description).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<StockAuditStatus>> GetAllStockAuditStatus(CancellationToken token = default)
    {
        return await _context.StockAuditStatuses.AsNoTracking().OrderBy(c => c.SortId).ToListAsync();
    }

    public async Task<IEnumerable<VehicleStatus>> GetAllVehicleStatus(CancellationToken token = default)
    {
        return await _context.VehicleStatuses.AsNoTracking().ToListAsync();
    }

    public async Task<IEnumerable<VehicleStatus>> GetAllActiveVehicleStatus(CancellationToken token = default)
    {
        return await _context.VehicleStatuses.AsNoTracking().ToListAsync();
    }

    public async Task<VehicleStatus> GetVehicleStatusById(int Id, CancellationToken token = default)
    {
        return await _context.VehicleStatuses.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<FuelType>> GetAllFuelType(CancellationToken token = default)
    {
        return await _context.FuelTypes.AsNoTracking().ToListAsync();
    }

    public async Task<IEnumerable<FuelType>> GetAllActiveFuelType(CancellationToken token = default)
    {
        return await _context.FuelTypes.AsNoTracking().OrderBy(c => c.SortId).Where(c => c.IsActive.Value == true).ToListAsync();
    }

    public async Task<FuelType> GetFuelTypeById(int Id, CancellationToken token = default)
    {
        return await _context.FuelTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<FleetType>> GetAllFleetType(CancellationToken token = default)
    {
        return await _context.FleetTypes.AsNoTracking().ToListAsync();
    }

    public async Task<IEnumerable<FleetType>> GetAllActiveFleetType(CancellationToken token = default)
    {
        return await _context.FleetTypes.AsNoTracking().OrderBy(c => c.SortId).Where(c => c.IsActive.Value == true).ToListAsync();
    }

    public async Task<FleetType> GetFleetTypeById(int Id, CancellationToken token = default)
    {
        return await _context.FleetTypes.AsNoTracking().Where(c => c.Id == Id).FirstOrDefaultAsync();
    }
}
