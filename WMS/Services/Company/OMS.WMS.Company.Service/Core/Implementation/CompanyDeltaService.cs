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
using OMS.WMS.Company.Service.Core.Interfaces;
using OMS.WMS.Company.Service.Command.Retailer;

public class CompanyDeltaService : ICompanyDeltaService
{
    private readonly OMSWMSDbContext _context;
    private readonly IRepositoryService<CompanyDeltaSynch> _repositoryService;
    
    public CompanyDeltaService(
            OMSWMSDbContext context, IRepositoryService<CompanyDeltaSynch> repositoryService )
    {
        _context = context; 
        _repositoryService = repositoryService;
    }
       
    public async Task<CompanyDeltaSynch> SaveDelta(CompanyDeltaSynch delta)
    {
        Guid id = Guid.Empty;
        if (delta.CompanyId != Guid.Empty)
            id = delta.CompanyId;

        if (id == Guid.Empty)
            throw (new Exception("Company ID cannot be empty"));
        var companyDelta = await GetCompanyDelta(id);

        if (companyDelta != null)
        {
            companyDelta.Modified = DateTime.Now;
            if (delta.ModifiedBy != null)
                companyDelta.ModifiedBy = delta.ModifiedBy.Value;
            _context.Update(companyDelta);
            //await SaveDelta(companyDelta);
        }
        else
        {
            companyDelta = new CompanyDeltaSynch();
            companyDelta.Id = Guid.NewGuid();
            companyDelta.CompanyId = delta.CompanyId;
            companyDelta.IsComplete = false;
            companyDelta.SynchDate = new DateTime(1900, 1, 1);
            companyDelta.CreatedBy = delta.CreatedBy;
            companyDelta.Created = DateTime.Now;
            await _context.CompanyDeltaSynches.AddAsync(companyDelta);
        }
        return companyDelta;
    }

    public async Task<CompanyDeltaSynch> GetCompanyDelta(Guid companyId)
    {
        var query = from a in _context.CompanyDeltaSynches
                    where a.CompanyId == companyId && a.IsComplete == false
                    select a;

        return await query.FirstOrDefaultAsync();
    }

    //public async Task<CompanyDeltaSynch> SaveDeltaDetail(Guid? companyId, Guid? modifiedBy, DateTime modifiedDate)
    //{
    //    Guid id = Guid.Empty;
    //    if(companyId != null)
    //        id = companyId.Value;

    //    if (id == Guid.Empty)
    //        throw (new Exception("Company ID cannot be empty"));
    //    var companyDelta = await GetCompanyDelta(id);

    //    if (companyDelta != null)
    //    {
    //        companyDelta.Modified = DateTime.Now;
    //        if(modifiedBy != null)
    //            companyDelta.ModifiedBy = modifiedBy.Value;
    //        await SaveDelta(companyDelta);
    //    }
    //    else
    //    {
    //        companyDelta = new CompanyDeltaSynch();
    //        companyDelta.Id = Guid.NewGuid();
    //        companyDelta.CompanyId = companyId.Value;
    //        companyDelta.IsComplete = false;            
    //        companyDelta.SynchDate = new DateTime(1900, 1, 1);
    //        companyDelta.CreatedBy = Guid.Empty;
    //        companyDelta.Created = DateTime.Now;
    //        await _context.CompanyDeltaSynches.AddAsync(companyDelta);
    //    }
    //    return companyDelta;
    //}
}