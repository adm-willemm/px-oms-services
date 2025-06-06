using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;

namespace OMS.WMS.Company.Service.Core.Implementation;

using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using System.Linq.Expressions;
using MongoDB.Driver.Core.Operations;
using System.Threading;
using System.Collections.Generic;
using OMS.WMS.Company.Data.Filters;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Domain.Enums;
using System.ComponentModel.Design;
using System.Data.Common;
using OMS.WMS.Company.Data.Responses.Retailers;
using Mapster;
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.EntityFrameworkCore.Storage;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

public class CompanyService : ICompanyService
{
    private readonly OMSWMSDbContext _context;

    private readonly IRepositoryService<Company> _repositoryService;
    private readonly IRepositoryService<Address> _companyAddressesService;
    private readonly IRepositoryService<CompanyType> _companyTypeService;
    //private readonly IRepositoryService<CompanyContactPerson> _companyContactPersonsService;
    private readonly IRepositoryService<BusinessCategory> _businessCategoriesService;

    private readonly IRepositoryService<Bank> _bankService;
    private readonly IRepositoryService<BankAccountType> _bankAccountTypeService;
    private readonly IRepositoryService<BankBranch> _bankBranchService;
    private readonly IRepositoryService<CompanyBankDetail> _companyBankDetailService;
    private readonly IRepositoryService<CompanyDocument> _companyDocumentService;    
    private ICompanyDeltaService _companyDeltaService;

    private readonly IRepositoryService<WHTClass> _whtClassService;
    private readonly IRepositoryService<WHTType> _whtTypeService;

    private readonly IRepositoryService<CompanyAudit> _repositoryAuditService;

    public CompanyService(
            OMSWMSDbContext context,
            IRepositoryService<Company> repositoryService,
            IRepositoryService<Address> companyAddressesService,
            IRepositoryService<CompanyType> companyTypeService,
            IRepositoryService<BusinessCategory> businessCategoriesService,
            //IRepositoryService<CompanyContactPerson> companyContactPersonsService,
            IRepositoryService<Bank> bankService,
            IRepositoryService<BankAccountType> bankAccountTypeService,
            IRepositoryService<BankBranch> bankBranchService,
            IRepositoryService<CompanyBankDetail> companyBankDetailService,
            IRepositoryService<CompanyDocument> companyDocumentService,            
            ICompanyDeltaService companyDeltaService,
            IRepositoryService<WHTClass> whtClassService,
            IRepositoryService<WHTType> whtTypeService,
            IRepositoryService<CompanyAudit> repositoryAuditService)
    {
        _context = context;
        _repositoryService = repositoryService;
        _companyAddressesService = companyAddressesService;
        _companyTypeService = companyTypeService;
        //_companyContactPersonsService = companyContactPersonsService;
        _bankService = bankService;
        _bankAccountTypeService = bankAccountTypeService;
        _bankBranchService = bankBranchService;
        _companyBankDetailService = companyBankDetailService;
        _businessCategoriesService = businessCategoriesService;
        _companyDocumentService = companyDocumentService;
        _companyDeltaService = companyDeltaService;
        _whtClassService = whtClassService;
        _whtTypeService = whtTypeService;
        _repositoryAuditService = repositoryAuditService;
    }

    public async Task<Company> CreateCompany(Company model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));


        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                model.Id = Guid.NewGuid();

                model.CompanyStatusId = (int)CompanyStatusEnum.InProgress;
                model.IsActive = false;

                await _companyDeltaService.SaveDelta(new CompanyDeltaSynch()
                {
                    Created = DateTime.Now,
                    CompanyId = model.Id,
                    IsActive = true,
                    IsComplete = false,
                    CreatedBy = model.CreatedBy
                });

                await _context.Companies.AddAsync(model);

                // Add Initial Company Audit or History Record
                var companyAudit = model.Adapt<CompanyAudit>();
                companyAudit.HistoryId = Guid.NewGuid();
                companyAudit.VersionId = 1;
                _context.CompanyAudits.Add(companyAudit);


                if (model.ContextId != null)
                {
                    var contextId = model?.ContextId ?? 0;
                    if (contextId == ((int)CompanyContextIdFilter.Retailer))
                    {
                        int retailerId = 0;
                        using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
                        {
                            cmd.CommandText = "SELECT dbo.GetNextRetailerProfileStartId()";
                            cmd.Transaction = trans.GetDbTransaction();
                            retailerId = (int)await cmd.ExecuteScalarAsync();
                        }

                        //*****Add Default Company Context Retailer
                        var retailerProfile = new RetailerProfile()
                        {
                            CompanyId = model.Id,
                            RetailerStatusId = 1,
                            RetailerId = retailerId.ToString().PadLeft(6, '0'),
                            Code = "000",
                            OnlinePriv = "000",
                            DepositAmount = 0,

                            CommissionClassId = 1,
                            CashingTypeId = 2,
                            ITCRiskTypeId = 1,
                            IsActive = false,
                            Created = model.Created,
                            CreatedBy = model.CreatedBy,
                            Modified = model.Modified,
                            ModifiedBy = model.ModifiedBy,
                            IsDeleted = false

                        };
                        await _context.RetailerProfiles.AddAsync(retailerProfile);

                        // Add Initial Retailer Profile Audit or History Record
                        var retailerProfileAudit = retailerProfile.Adapt<RetailerProfileAudit>();
                        retailerProfileAudit.HistoryId = Guid.NewGuid();
                        retailerProfileAudit.VersionId = 1;
                        _context.RetailerProfileAudits.Add(retailerProfileAudit);

                        //Add the default tellers
                        for (int i = 0; i <= 1; i++)
                        {
                            var retailerTeller = new RetailerTeller()
                            {
                                Id = Guid.NewGuid(),
                                CompanyId = model.Id,
                                Created = DateTime.Now,
                                CreatedBy = model.CreatedBy,
                                TemplateId = 3,
                                DefaultLangCode = "en",
                                FinancialClass = "3",
                                TellerSSTId = (int)TellerSSTEnum.Teller,
                                TellerTypeId = 3,
                                TellerNumber = retailerProfile.RetailerId + "0" + i.ToString()
                            };

                            //Check to enable only the first teller
                            if (i == 0)
                                retailerTeller.IsActive = true;
                            else
                                retailerTeller.IsActive = false;

                            await _context.RetailerTellers.AddAsync(retailerTeller);

                            // Add Initial Retailer Teller Audit or History Record
                            var retailerTellerAudit = retailerTeller.Adapt<RetailerTellerAudit>();
                            retailerTellerAudit.HistoryId = Guid.NewGuid();
                            retailerTellerAudit.VersionId = 1;
                            _context.RetailerTellerAudits.Add(retailerTellerAudit);

                        }

                        //Add the default terminals
                        for (int i = 0; i <= 1; i++)
                        {
                            var retailerTerminal = new RetailerTerminal()
                            {
                                Id = Guid.NewGuid(),
                                CompanyId = model.Id,
                                Created = DateTime.Now,
                                TemplateId = 2,
                                FinancialClassId = 4,
                                CommissionClassId = 1,
                                ActivationDate = DateTime.Now,
                                CreatedBy = model.CreatedBy,
                                IsActive = false,
                                RetailerTellerId = new Guid(),
                                TerminalNumber = retailerProfile.RetailerId + "0" + i.ToString(),
                                TerminalTypeId = 2
                            };

                            //Check to enable only the first terminal
                            if (i == 0)
                                retailerTerminal.IsActive = true;
                            else
                                retailerTerminal.IsActive = false;


                            await _context.RetailerTerminals.AddAsync(retailerTerminal);

                            // Add Initial Retailer Terminal Audit or History Record
                            var retailerTerminalAudit = retailerTerminal.Adapt<RetailerTerminalAudit>();
                            retailerTerminalAudit.HistoryId = Guid.NewGuid();
                            retailerTerminalAudit.VersionId = 1;
                            _context.RetailerTerminalAudits.Add(retailerTerminalAudit);
                        }

                        var warehouseType = await _context.WarehouseTypes.FirstOrDefaultAsync(x => x.Code == "RET");
                        _context.Warehouses.Add(new Warehouse()
                        {
                            Id = Guid.NewGuid(),
                            CompanyId = model.Id,
                            WarehouseTypeId = warehouseType.Id,
                            SageEvoTypeId = 1,
                            Code = retailerId.ToString(),
                            Description = model.CompanyName,
                            GPSLocation = "0.00,0.00",
                            CreatedBy = model.CreatedBy,
                            Created = model.Created,
                            IsActive = model.IsActive.Value,
                            Modified = model.Modified,
                            ModifiedBy = model.ModifiedBy,
                            IsDeleted = model.IsDeleted.Value
                        });



                    }
                    else if (contextId == ((int)CompanyContextIdFilter.Supplier))
                    {
                        //*****Add Default Company Context Supplier
                        var supplierProfile = new Supplier()
                        {
                            CompanyId = model.Id,
                            Code = "000",
                            Description = model.CompanyName
                        };
                        await _context.Suppliers.AddAsync(supplierProfile);

                        var warehouseType = await _context.WarehouseTypes.FirstOrDefaultAsync(x => x.Code == "DEP");
                        _context.Warehouses.Add(new Warehouse()
                        {
                            Id = Guid.NewGuid(),
                            CompanyId = model.Id,
                            WarehouseTypeId = warehouseType.Id,
                            SageEvoTypeId = 1,
                            Code = (model.Code != null) ? model.Code : "00",
                            Description = model.CompanyName,
                            GPSLocation = "0.00,0.00",
                            CreatedBy = model.CreatedBy,
                            Created = model.Created,
                            IsActive = model.IsActive.Value,
                            Modified = model.Modified,
                            ModifiedBy = model.ModifiedBy,
                            IsDeleted = model.IsDeleted.Value
                        });
                    }
                    else if (contextId == ((int)CompanyContextIdFilter.Courier))
                    {
                        //*****Add Default Company Context Company
                        var courierProfile = new Courier()
                        {
                            CompanyId = model.Id,
                            HasSLA = false
                        };
                        await _context.Couriers.AddAsync(courierProfile);

                        var warehouseType = await _context.WarehouseTypes.FirstOrDefaultAsync(x => x.Code == "MOBC");
                        _context.Warehouses.Add(new Warehouse()
                        {
                            Id = Guid.NewGuid(),
                            CompanyId = model.Id,
                            WarehouseTypeId = warehouseType.Id,
                            SageEvoTypeId = 1,
                            Code = (model.Code != null) ? model.Code : "00",
                            Description = model.CompanyName,
                            GPSLocation = "0.00,0.00",
                            CreatedBy = model.CreatedBy,
                            Created = model.Created,
                            IsActive = model.IsActive.Value,
                            Modified = model.Modified,
                            ModifiedBy = model.ModifiedBy,
                            IsDeleted = model.IsDeleted.Value
                        });
                    }
                    else
                    {
                        var warehouseType = await _context.WarehouseTypes.FirstOrDefaultAsync(x => x.Code == "DEP");
                        _context.Warehouses.Add(new Warehouse()
                        {
                            Id = Guid.NewGuid(),
                            CompanyId = model.Id,
                            WarehouseTypeId = warehouseType.Id,
                            SageEvoTypeId = 1,
                            Code = (model.Code != null) ? model.Code : "00",
                            Description = model.CompanyName,
                            GPSLocation = "0.00,0.00",
                            CreatedBy = model.CreatedBy,
                            Created = model.Created,
                            IsActive = model.IsActive.Value,
                            Modified = model.Modified,
                            ModifiedBy = model.ModifiedBy,
                            IsDeleted = model.IsDeleted.Value
                        });
                    }
                }

                _context.CompanyStatusChanges.Add(new CompanyStatusChange()
                {
                    CompanyId = model.Id,
                    CompanyStatusId = model.CompanyStatusId.Value,
                    CreatedBy = model.CreatedBy,
                    Created = model.Created,
                    IsActive = model.IsActive.Value,
                    Modified = model.Modified,
                    ModifiedBy = model.ModifiedBy,
                    IsDeleted = model.IsDeleted.Value
                });


                if (model.ContextId != null)
                {
                    if (model.ContextId == ((int)CompanyContextIdFilter.Company))
                    {
                        var countOfSavedEntities = await _context.SaveChangesAsync();
                        await trans.CommitAsync();
                        if (countOfSavedEntities == 5)
                        {                          
                            return model;
                        }
                    }
                    else
                    {
                        var countOfSavedEntities = await _context.SaveChangesAsync();
                        await trans.CommitAsync();
                        if (countOfSavedEntities == 6)
                            return model;
                        else if (countOfSavedEntities == 15)
                            return model;
                    }
                }
                else
                {
                    // Rollback transaction context not valid
                    await trans.RollbackAsync();
                }
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync();
                throw;
            }
        }

        return null;
    }
    public async Task<Address> CreateCompanyAddress(Address model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId.Value, ModifiedBy = model.ModifiedBy, Modified = DateTime.Now });

        //await _context.CompanyAddresses.AddAsync(model);
        if (await _context.SaveChangesAsync() == 1)
            return model;

        return null;
    }
    public async Task<bool> CreateCompanyPerson(Guid companyId, Guid personId)
    {
        if (companyId.IsEmpty())
            throw new ArgumentNullException(nameof(companyId));

        if (personId.IsEmpty())
            throw new ArgumentNullException(nameof(personId));

        var person = await _context.People.SingleAsync(e => e.Id == personId);
        var company = await _context.Companies.SingleAsync(e => e.Id == companyId);
        company.CompanyPersons.Add(person);

        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = companyId, ModifiedBy = Guid.Empty, Modified = DateTime.Now });

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateCompany(Company model)
    {
        bool updated = false;

        if (model == null)
            throw new ArgumentNullException(nameof(model));    

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {

                var company = _context.Companies.Where(a => a.Id == model.Id).AsNoTracking().FirstOrDefault();

                if (company != null)
                {
                    if (company.CompanyStatusId != model.CompanyStatusId)
                    {
                        //Write to the table
                        _context.CompanyStatusChanges.Add(new CompanyStatusChange()
                        {
                            CompanyId = model.Id,
                            CompanyStatusId = model.CompanyStatusId.Value,
                            CreatedBy = model.ModifiedBy.Value,
                            Created = model.Modified.Value,
                            IsActive = model.IsActive.Value,
                            Modified = model.Modified,
                            ModifiedBy = model.ModifiedBy,
                            IsDeleted = model.IsDeleted.Value
                        });
                    }

                }

                int companyVersionId = 0;
                using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
                {
                    cmd.CommandText = "SELECT dbo.fn_NextCompanyVersionId(@companyId)";
                    cmd.Transaction = trans.GetDbTransaction();

                   SqlParameter param1 = new SqlParameter();
                    param1.ParameterName = "@companyId";
                    param1.SqlDbType = SqlDbType.UniqueIdentifier;
                    param1.Value = model.Id;

                    // pass parameter to the SQL Command
                    cmd.Parameters.Add(param1);
                    companyVersionId = (int)await cmd.ExecuteScalarAsync();
                }

                var companyAudit = model.Adapt<CompanyAudit>();
                companyAudit.HistoryId = Guid.NewGuid();
                companyAudit.VersionId = companyVersionId;



                _context.Companies.Update(model);
                await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.Id, ModifiedBy = Guid.Empty, Modified = DateTime.Now });

                _context.CompanyAudits.Add(companyAudit);

                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync();
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync();
                throw;
            }
        }

        return updated;
    }
    public async Task<bool> UpdateCompanyAddress(Address model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId.Value, ModifiedBy = Guid.Empty, Modified = DateTime.Now });
        _context.Addresses.Update(model);

        return await _context.SaveChangesAsync() > 0;
    }
    //public async Task<bool> UpdateCompanyContact(CompanyContactPerson model)
    //{
    //    if (model == null)
    //        throw new ArgumentNullException(nameof(model));

    //    //_context.CompanyContactPeople.Update(model);

    //    return await _context.SaveChangesAsync() > 0;
    //}

    public async Task<PageData<Company>> GetAllCompanies(PaginationModel pagination, GetCompaniesFilter filter, CancellationToken token = default)
    {
        Expression<Func<Company, bool>> query_filter = BuildFilterParams(filter);
        return await _repositoryService.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendLeanCompanyIncludes(),
                                pagination.SortBy, token);
    }
    private static Expression<Func<Company, bool>> BuildFilterParams(GetCompaniesFilter filter)
    {
        Expression<Func<Company, bool>> predicate = e => true;

        if (filter == null || !filter.MustApplyFilter())
        {
            predicate = predicate.And(e => e.ContextId != (int)CompanyContextIdFilter.Lead);
            return predicate;
        }

        if (!filter.CurrentUserId.Equals(Guid.Empty))
        {
            predicate = predicate.And(e => e.PersonCompanyAccess.Any(pca => pca.ids_usr_sub == filter.CurrentUserId));
        }

        if (filter.CompanyId.Length > 0 && filter.CompanyId.All(e => !e.Equals(Guid.Empty)))
        {
            predicate = predicate.And(e => filter.CompanyId.Contains(e.Id));
        }

        predicate = predicate.And(e => e.ContextId != (int)CompanyContextIdFilter.Lead);

        if (filter.ContextId.HasValue && filter.ContextId.Value != null)
        {
            predicate = predicate.And(e => e.ContextId == filter.ContextId.Value);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>
                e.CompanyName.Contains(filter.TryMatch) ||
                e.TradingAs.Contains(filter.TryMatch) ||
                e.CKRegNo.Contains(filter.TryMatch) ||
                e.VatRegNumber.Contains(filter.TryMatch) ||
                (e.RetailerProfile != null && e.RetailerProfile.RetailerId == filter.TryMatch));
        }

        if (filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }
        if (!string.IsNullOrEmpty(filter.TradingAs))
        {
            predicate = predicate.And(e => e.TradingAs.Contains(filter.TradingAs));
        }
        if (!string.IsNullOrEmpty(filter.CompanyName))
        {
            predicate = predicate.And(e => e.CompanyName.Contains(filter.CompanyName));
        }        
        if (!string.IsNullOrEmpty(filter.CKRegNo))
        {
            predicate = predicate.And(e => e.CKRegNo.Contains(filter.CKRegNo));
        }
        if (!string.IsNullOrEmpty(filter.VatRegNumber))
        {
            predicate = predicate.And(e => e.VatRegNumber.Contains(filter.VatRegNumber));
        }
        if (!string.IsNullOrEmpty(filter.RetailerId))
        {
            predicate = predicate.And(e => e.RetailerProfile != null && e.RetailerProfile.RetailerId.Contains(filter.RetailerId));
        }

        if (!string.IsNullOrEmpty(filter.RetailerTypeCode))
        {
            predicate = predicate.And(e => e.RetailerProfile != null && e.RetailerProfile.RetailerType != null && e.RetailerProfile.RetailerType.Code == filter.RetailerTypeCode);
        }

        if (filter.BBBEEAffidavitDate != null)
        {
            var dayAddOffset = filter.BBBEEAffidavitDate.Value.AddDays(1);
            predicate = predicate.And(e => e.BBBEEAffidavitDate >= filter.BBBEEAffidavitDate & e.BBBEEAffidavitDate < dayAddOffset);
        }

        if (filter.BBBEEAffidavitExpiryDate != null)
        {
            var dayAddOffset = filter.BBBEEAffidavitExpiryDate.Value.AddDays(1);
            predicate = predicate.And(e => e.BBBEEAffidavitExpiryDate >= filter.BBBEEAffidavitExpiryDate & e.BBBEEAffidavitExpiryDate < dayAddOffset);
        }

        if (filter.BBBEECertificateDate != null)
        {
            var dayAddOffset = filter.BBBEECertificateDate.Value.AddDays(1);
            predicate = predicate.And(e => e.BBBEECertificateDate >= filter.BBBEECertificateDate & e.BBBEECertificateDate < dayAddOffset);
        }

        if (filter.BBBEECertificateExpiryDate != null)
        {
            var dayAddOffset = filter.BBBEECertificateExpiryDate.Value.AddDays(1);
            predicate = predicate.And(e => e.BBBEECertificateExpiryDate >= filter.BBBEECertificateExpiryDate & e.BBBEECertificateExpiryDate < dayAddOffset);
        }

        if (filter.IsVATRegistered.HasValue)
        {
            predicate = predicate.And(e => e.IsVatRegistered == filter.IsVATRegistered.Value);
        }

        if (filter.BBBEECertificate.HasValue)
        {
            predicate = predicate.And(e => e.BBBEECertificate == filter.BBBEECertificate.Value);
        }

        if (filter.BBBEEAffidavit.HasValue)
        {
            predicate = predicate.And(e => e.BBBEEAffidavit == filter.BBBEEAffidavit.Value);
        }

        if (!string.IsNullOrEmpty(filter.TaxName))
        {
            predicate = predicate.And(e => e.TaxName.Contains(filter.TaxName));
        }

        if (filter.RegionId.HasValue && filter.RegionId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.RegionId == filter.RegionId.Value);
        }

        if (!string.IsNullOrEmpty(filter.RegionName))
        {
            predicate = predicate.And(e => e.Region != null && e.Region.Description.Contains(filter.RegionName));
        }

        if (filter.BusinessCategoryId.HasValue && filter.BusinessCategoryId.Value > 0)
        {
            predicate = predicate.And(e => e.BusinessCategoryId == filter.BusinessCategoryId.Value);
        }

        if (filter.CompanyStatusId.HasValue && filter.CompanyStatusId.Value > 0)
        {
            predicate = predicate.And(e => e.CompanyStatusId == filter.CompanyStatusId.Value);
        }

        if (filter.CompanyTypeId.HasValue && filter.CompanyTypeId.Value > 0)
        {
            predicate = predicate.And(e => e.CompanyTypeId == filter.CompanyTypeId.Value);
        }


        return predicate;
    }
    public async Task<Company> GetCompanyById(Guid id)
        => await _repositoryService.GetByKeyAsync(filter: e => e.Id == id, includeFunc: query => query.ExtendCompanyIncludes());
    public async Task<IEnumerable<CompanyType>> GetCompanyTypes()
        => await _companyTypeService.GetAsync(filter: e => e.IsActive);

    public async Task<IEnumerable<BusinessCategory>> GetBusinessCategories()
        => await _businessCategoriesService.GetAsync(filter: e => e.IsActive);
    public async Task<IEnumerable<CompanyStatus>> GetCompanyStatuses()
        => await _context.CompanyStatuses.Where(e => e.IsActive).ToListAsync();
    public async Task<Address> GetCompanyAddress(Guid companyId)
        => await _companyAddressesService.GetSingleAsync(
                            includeFunc: query => query.Include(e => e.Company).Include(e => e.AddressType),
                            filter: e => e.CompanyId == companyId);
    public async Task<IEnumerable<Address>> GetCompanyAddresses(Guid companyId)
        => await _companyAddressesService.GetAsync(
                            includeFunc: query => query.Include(e => e.AddressType).Include(e => e.Company),
                            filter: e => e.CompanyId == companyId);
    //public async Task<CompanyContactPerson> GetCompanyContactPerson(Guid companyId, Guid personId, int contactTypeId)
    //    => await _companyContactPersonsService.GetSingleAsync(filter: e => e.CompanyId == companyId && e.PersonId == personId && e.ContactTypeId == contactTypeId);
    //public async Task<IEnumerable<CompanyContactPerson>> GetAllCompanyContacts(Guid companyId)
    //    => await _companyContactPersonsService.GetAsync(
    //                        includeFunc: query => query.Include(e => e.Person).Include(e => e.ContactType),
    //                        filter: e => e.CompanyId == companyId);

    public async Task<CompanyBankDetail> CreateCompanyBankDetail(CompanyBankDetail model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        await _context.CompanyBankDetails.AddAsync(model);

        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId, ModifiedBy = Guid.Empty, Modified = DateTime.Now });

        // Add Initial Company Bank Detail Audit or History Record
        var companyBankDetailAudit = model.Adapt<CompanyBankDetailAudit>();
        companyBankDetailAudit.HistoryId = Guid.NewGuid();
        companyBankDetailAudit.VersionId = 1;
        _context.CompanyBankDetailAudits.Add(companyBankDetailAudit);


        await _context.SaveChangesAsync();

        return model;
    }

    public async Task<bool> UpdateCompanyBankDetail(CompanyBankDetail model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        _context.CompanyBankDetails.Update(model);

        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId, ModifiedBy = Guid.Empty, Modified = DateTime.Now });

        // Add Next Company Bank Detail VersionId Audit or History Record
        int companyBankDetailVersionId = 0;
        using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
        {
            cmd.CommandText = "SELECT dbo.fn_NextCompanyBankDetailAuditVersionId(@id)";

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@id";
            param1.SqlDbType = SqlDbType.UniqueIdentifier;
            param1.Value = model.Id;

            // pass parameter to the SQL Command
            cmd.Parameters.Add(param1);

            await _context.Database.OpenConnectionAsync();
            companyBankDetailVersionId = (int)await cmd.ExecuteScalarAsync();
            await _context.Database.CloseConnectionAsync();
        }

        var companyBankDetailAudit = model.Adapt<CompanyBankDetailAudit>();
        companyBankDetailAudit.HistoryId = Guid.NewGuid();
        companyBankDetailAudit.VersionId = companyBankDetailVersionId;

        _context.CompanyBankDetailAudits.Add(companyBankDetailAudit);


        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<PageData<Bank>> GetAllBanks(PaginationModel pagination, GetBanksFilter filter, CancellationToken token = default)
    {
        Expression<Func<Bank, bool>> query_filter = BuildFilterParams(filter);
        return await _bankService.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendBankIncludes(),
                                pagination.SortBy, token);
    }

    public async Task<PageData<CompanyBankDetail>> GetAllCompanyBanksDetails(PaginationModel pagination, GetCompanyBankDetailsFilter filter, CancellationToken token = default)
    {
        Expression<Func<CompanyBankDetail, bool>> query_filter = BuildFilterParams(filter);
        return await _companyBankDetailService.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendCompanyBankDetailsIncludes(),
                                pagination.SortBy, token);
    }
    private static Expression<Func<Bank, bool>> BuildFilterParams(GetBanksFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<Bank, bool>> predicate = e => true;

        if (filter.BankId.HasValue && filter.BankId.Value != null)
        {
            predicate = predicate.And(e => e.Id == filter.BankId.Value);
        }

        if (filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>
                e.Description.Contains(filter.TryMatch));
        }

        if (!string.IsNullOrEmpty(filter.Description))
        {
            predicate = predicate.And(e => e.Description.Contains(filter.Description));
        }

        if (!string.IsNullOrEmpty(filter.Code))
        {
            predicate = predicate.And(e => e.Code.Contains(filter.Code));
        }

        return predicate;
    }

    private static Expression<Func<CompanyBankDetail, bool>> BuildFilterParams(GetCompanyBankDetailsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<CompanyBankDetail, bool>> predicate = e => true;

        if (filter.Id.HasValue && filter.Id.Value != null)
        {
            predicate = predicate.And(e => e.Id == filter.Id.Value);
        }

        if (filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (filter.IsDeleted.HasValue)
        {
            predicate = predicate.And(e => e.IsDeleted == filter.IsDeleted.Value);
        }

        if (filter.IsVerified.HasValue)
        {
            predicate = predicate.And(e => e.IsVerified == filter.IsVerified.Value);
        }

        if (filter.CompanyId.HasValue && filter.CompanyId.Value != null)
        {
            predicate = predicate.And(e => e.CompanyId == filter.CompanyId.Value);
        }

        if (filter.BankAccountTypeId.HasValue && filter.BankAccountTypeId.Value != null)
        {
            predicate = predicate.And(e => e.BankAccountTypeId == filter.BankAccountTypeId.Value);
        }

        if (filter.BankBranchId.HasValue && filter.BankBranchId.Value != null)
        {
            predicate = predicate.And(e => e.BankBranchId == filter.BankBranchId.Value);
        }

        if (filter.BankId.HasValue && filter.BankId.Value != null)
        {
            predicate = predicate.And(e => e.BankId == filter.BankId.Value);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>
                e.AccountNo.Contains(filter.TryMatch));
        }

        if (!string.IsNullOrEmpty(filter.BankName))
        {
            predicate = predicate.And(e => e.Bank.Description.Contains(filter.BankName));
        }

        if (!string.IsNullOrEmpty(filter.BankBranchName))
        {
            predicate = predicate.And(e => e.BankBranch.Description.Contains(filter.BankBranchName));
        }

        if (!string.IsNullOrEmpty(filter.AccountNo))
        {
            predicate = predicate.And(e => e.AccountNo.Contains(filter.AccountNo));
        }

        return predicate;
    }
    public async Task<Bank> GetBankById(int id)
        => await _bankService.GetByKeyAsync(filter: e => e.Id == id, includeFunc: query => query.ExtendBankIncludes());

    public async Task<CompanyBankDetail> GetCompanyBankDetails(Guid companyId, int bankId, int bankAccountTypeId, int bankBranchId)
        => await _companyBankDetailService.GetSingleAsync(
                            includeFunc: query => query.Include(e => e.Company).Include(e => e.Bank).Include(e => e.BankAccountType).Include(e => e.BankBranch),
                            filter: e => e.CompanyId == companyId && e.BankId == bankId && e.BankAccountTypeId == bankAccountTypeId && e.BankBranchId == bankBranchId);

    public async Task<IEnumerable<BankBranch>> GetBankBranchesByBankId(int bankId)
        => await _bankBranchService.GetAsync(
                            includeFunc: query => query,
                            filter: e => e.BankId == bankId);
    public async Task<IEnumerable<CompanyBankDetail>> GetAllCompanyBankDetailsByCompanyId(Guid companyId)
        => await _companyBankDetailService.GetAsync(
                            includeFunc: query => query.Include(e => e.Company).Include(e => e.Bank).Include(e => e.BankAccountType).Include(e => e.BankBranch),
                            filter: e => e.CompanyId == companyId && e.IsActive);


    public async Task<BankAccountType> GetBankAccountTypeById(int id)
        => await _bankAccountTypeService.GetByKeyAsync(filter: e => e.Id == id, includeFunc: query => query.ExtendIncludes());

    public async Task<BankBranch> GetBankBranchById(int id)
        => await _bankBranchService.GetByKeyAsync(filter: e => e.Id == id, includeFunc: query => query.ExtendIncludes());

    public async Task<CompanyBankDetail> GetCompanyBankDetailById(Guid id)
        => await _companyBankDetailService.GetByKeyAsync(filter: e => e.Id == id, includeFunc: query => query.ExtendCompanyBankDetailsIncludes());

    public async Task<IEnumerable<BankAccountType>> GetAllBankAccountTypes()
    => await _bankAccountTypeService.GetAsync(filter: e => e.IsActive);

    public async Task<IEnumerable<Bank>> GetAllActiveBanks()
   => await _bankService.GetAsync(filter: e => e.IsActive);

    public async Task<PageData<CompanyDocument>> GetAllCompanyDocuments(PaginationModel pagination, GetCompanyDocumentsFilter filter, CancellationToken token = default)
    {
        Expression<Func<CompanyDocument, bool>> query_filter = BuildFilterParams(filter);
        return await _companyDocumentService.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendCompanyDocumentIncludes(),
                                pagination.SortBy, token);
    }

    public async Task<IEnumerable<Company>> GetCompaniesByPersonId(Guid personId)
    {
        List<Company> companies = await _repositoryService.GetAsync(filter: e => e.IsActive.Value, includeFunc: a => a.Include(x => x.CompanyPersons));
        companies = companies
                .Where(s => s.CompanyPersons
                .Any(x => x.Id == personId)).ToList();
        return companies;
    }
    public async Task<IEnumerable<SequenceNumber>> GetSequenceNumbers()
    {
        List<SequenceNumber> sequenceNumbers = await _context.SequenceNumbers.OrderBy(a => a.Id).ToListAsync();
        return sequenceNumbers;
    }

    private static Expression<Func<CompanyDocument, bool>> BuildFilterParams(GetCompanyDocumentsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        Expression<Func<CompanyDocument, bool>> predicate = e => true;

        if (filter.CompanyId.HasValue && filter.CompanyId.Value != null)
        {
            predicate = predicate.And(e => e.CompanyId == filter.CompanyId);
        }

        if (!string.IsNullOrEmpty(filter.CompanyName))
        {
            predicate = predicate.And(e => e.Company.CompanyName.Contains(filter.CompanyName));
        }

        if (filter.DocumentTypeId.HasValue && filter.DocumentTypeId.Value != null)
        {
            predicate = predicate.And(e => e.Document.DocumentTypeId == filter.DocumentTypeId.Value);
        }

        if (filter.DocumentCategoryId.HasValue && filter.DocumentCategoryId.Value != null)
        {
            predicate = predicate.And(e => e.Document.DocumentCategoryId == filter.DocumentCategoryId.Value);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>

                e.Document.Description.Contains(filter.TryMatch) ||
                e.Document.FileName.Contains(filter.TryMatch));
        }

        if (filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.Document.IsActive == filter.IsActive.Value);
        }


        if (filter.IsDeleted.HasValue)
        {
            predicate = predicate.And(e => e.Document.IsDeleted == filter.IsDeleted.Value);
        }

        if (!string.IsNullOrEmpty(filter.Description))
        {
            predicate = predicate.And(e => e.Document.Description.Contains(filter.Description));
        }
        if (!string.IsNullOrEmpty(filter.FileName))
        {
            predicate = predicate.And(e => e.Document.FileName.Contains(filter.FileName));
        }

        if (!string.IsNullOrEmpty(filter.MimeType))
        {
            predicate = predicate.And(e => e.Document.MimeType.Contains(filter.MimeType));
        }

        return predicate;
    }

    public async Task<IEnumerable<WHTClassTypeResponse>> GetAllWHTClassWHTType(CancellationToken token = default)
    {
          var r = await (from type in _context.WHTTypes
                   join cls in _context.WHTClasses on type.Id equals cls.WHTTypeId
            orderby type.SortId, cls.SortId
            select new WHTClassTypeResponse { Id = cls.Id, WHTTypeId = type.Id, WHTCode = type.Code, Code = cls.Code, Description = cls.Description, WHTSalesAmount = cls.WHTSalesAmount, WHTValidationAmount = cls.WHTValidationAmount }).ToListAsync();
        return r;
    }

    public async Task<CompanyAudit> GetCompanyAuditByIdAndVersionId(Guid id, int versionId)
    => await _repositoryAuditService.GetByKeyAsync(filter: e => e.Id == id && e.VersionId == versionId, includeFunc: query => query.ExtendCompanyAuditIncludes());

    public async Task<IEnumerable<Company>> GetPersonCompanysByPersonId(Guid personId)
    {
        var person = await _context.People.Include(c => c.Companies).ThenInclude(c => c.CompanyType)
                        .Include(c => c.Companies).ThenInclude(c => c.CompanyStatus)
                        .Include(c => c.Companies).ThenInclude(c => c.RetailerProfile)
                        .Include(c => c.Companies).ThenInclude(c => c.Region)
                        .Include(c => c.Companies).ThenInclude(c => c.BusinessCategory).Where(c => c.Id == personId).FirstOrDefaultAsync();

        if (person == null)
        {
            return Enumerable.Empty<Company>();
        }
        else
        {
            return person.Companies.ToList();
        }
    }

    public async Task<IEnumerable<Company>> GetAllSuppliers()
    {
        return await _context.Companies.AsNoTracking().OrderBy(c => c.CompanyName).Where(c => c.ContextId == (int)CompanyContextIdFilter.Supplier ||
        c.ContextId == (int)CompanyContextIdFilter.Company).ToListAsync();
    }
}