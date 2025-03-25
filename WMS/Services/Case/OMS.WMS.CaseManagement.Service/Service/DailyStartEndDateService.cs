
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OMS.WMS.CaseManagement.Service.Filters;
using OMS.WMS.Data;
using OMS.WMS.Email.Service.Core.Interfaces;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using Microsoft.Data.SqlClient;
using BuildingBlocks.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System;

namespace OMS.WMS.CaseManagement.Service.Service;

public sealed class DailyStartEndTimeService : IDailyStartEndTimeService
{
    private readonly OMSWMSDbContext _context;
    private readonly IRepositoryService<DailyStartEndTime> _dailyStartEndTimeRepository;
    private readonly IRepositoryService<Person> _personRepository;
    private readonly IEmailService _emailService;
    private readonly AppSettings _appSettingsConfig;



    public DailyStartEndTimeService(OMSWMSDbContext context, IRepositoryService<DailyStartEndTime> dailyStartEndTimeRepository,
        IRepositoryService<Person> personRepository, IEmailService emailService, IOptions<AppSettings> appSettingsConfig)
    {
        _context = context;
        _dailyStartEndTimeRepository = dailyStartEndTimeRepository;
        _personRepository = personRepository;
        _emailService = emailService;
        _appSettingsConfig = appSettingsConfig.Value;
    }

    #region Daily Start End Time
    public async Task<DailyStartEndTime> CreateDailyStartEndTimeAsync(DailyStartEndTime dailyStartEndTime)
    {
        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.DailyStartEndTimes.AddAsync(dailyStartEndTime);

                var countOfSavedEntities = await _context.SaveChangesAsync();
                await trans.CommitAsync();

                return dailyStartEndTime;
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync();
                throw;
            }
        }
    }

    public async Task<bool> UpdateDailyStartEndTimeAsync(DailyStartEndTime dailyStartEndTime)  
    {
        bool updated = false;

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.Entry(dailyStartEndTime).State = EntityState.Modified;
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
    public async Task<bool> DeleteDailyStartEndTimeAsync(Guid Id) 
    {
        var instance = await _context.DailyStartEndTimes.FirstOrDefaultAsync(m => m.Id == Id);
        if (instance != null)
        {
            if ((DateTime.Now.Date - instance.Created.Date).TotalDays <= 7)
            {
                _context.DailyStartEndTimes.Remove(instance);
            }
            else
            {
                throw new InvalidDataException("7 days has already passed. Record cannot be deleted!");
            }

            return await _context.SaveChangesAsync() > 0;
        }

        throw new InvalidDataException("No matching record for specified Id, delete failed!");
    }   
    
    public async Task<DailyStartEndTime?> GetDailyStartEndTimeByIdAsync(Guid dailyStartEndTimeId) 
        => await _dailyStartEndTimeRepository.GetByKeyAsync(
                                    filter => filter.IsActive && filter.Id == dailyStartEndTimeId,
                                    query => query.Include(e => e.Region)
                                                .Include(e => e.Person));

    public async Task<DailyStartEndTime?> GetDailyStartEndTimeByCurrentDateAndFAIdAndVehicleRegNoAsync(DateTime CurrentDate, Guid FAId, string VehicleRegNo)
        => await _dailyStartEndTimeRepository.GetByKeyAsync(
                                    filter => filter.IsActive && filter.CurrentDate == CurrentDate && filter.PersonId == FAId && filter.VehicleRegNo == VehicleRegNo);

    public async Task<PageData<DailyStartEndTime>> GetDailyStartEndTimesAsync(PaginationModel Pagination, Filters.GetDailyStartEndTimeFilter filter, CancellationToken token = default)
    {
        List<Guid> listOfPersonIds = new List<Guid>();
        if (filter != null)
        {
            if (!string.IsNullOrEmpty(filter.FirstName))
            {
                var people = await _personRepository.GetAsync(c => c.FirstName.Contains(filter.FirstName));
                if (people != null)
                {
                     listOfPersonIds.AddRange(people.Select(p => p.Id).ToList());
                }
            }

            if (!string.IsNullOrEmpty(filter.Surname))
            {
                var people = await _personRepository.GetAsync(c => c.Surname.Contains(filter.Surname));
                if (people != null)
                {
                    foreach(var personId in people.Select(p => p.Id).ToList())
                    {
                        if (!listOfPersonIds.Contains(personId))
                        {
                            listOfPersonIds.Add(personId);
                        } 
                    }
                }
            }
        }

        Expression<Func<DailyStartEndTime, bool>> query_filter = BuildFilterParams(filter, listOfPersonIds);
        return await _dailyStartEndTimeRepository.GetPagedAsync(
                                Pagination, query_filter,
                                query => query.Include(e => e.Person)
                                              .Include(e => e.Region),
                                ((Pagination.SortBy != string.Empty) ? Pagination.SortBy : "Created|desc"), token);
    }

    private static Expression<Func<DailyStartEndTime, bool>> BuildFilterParams(GetDailyStartEndTimeFilter filter, List<Guid> listOfPersonIds)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<DailyStartEndTime, bool>> predicate = e => true;

        if (filter.RegionId.HasValue && filter.RegionId.Value != Guid.Empty)
            predicate = predicate.And(e => e.RegionId == filter.RegionId.Value);

        if (filter.FAId.HasValue && filter.FAId.Value != Guid.Empty)
            predicate = predicate.And(e => e.PersonId == filter.FAId.Value);

        if (filter.IsActive.IsNotNull() && filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }
        if (filter.IsDeleted.IsNotNull() && filter.IsDeleted.HasValue)
        {
            predicate = predicate.And(e => e.IsDeleted == filter.IsDeleted.Value);
        }

        if (!string.IsNullOrEmpty(filter.VehicleRegNo))
        {
            predicate = predicate.And(e => e.VehicleRegNo.Contains(filter.VehicleRegNo));
        }

        if (filter.CurrentDate.HasValue)
        {
            predicate = predicate.And(e => e.CurrentDate == filter.CurrentDate.Value);
        }

        if (!string.IsNullOrEmpty(filter.FirstName) || !string.IsNullOrEmpty(filter.Surname))
        {
            if (listOfPersonIds != null && listOfPersonIds.Count > 0)
            {
                predicate = predicate.And(e => listOfPersonIds.Contains(e.PersonId));
            }
        }

        if (filter.StartTime.HasValue)
        {
            predicate = predicate.And(e => e.StartTime == filter.StartTime.Value);
        }

        if (filter.EndTime.HasValue)
        {
            predicate = predicate.And(e => e.EndTime == filter.EndTime.Value);
        }

        return predicate;
    }

    public async Task<bool> VerifyDailyStartEndTimeExistsAsync(DailyStartEndTime dailyStartEndTime)
    {
        var result  = await _dailyStartEndTimeRepository.GetByKeyAsync(
                                    filter => filter.IsActive && filter.CurrentDate == dailyStartEndTime.CurrentDate && filter.PersonId == dailyStartEndTime.PersonId && filter.VehicleRegNo == dailyStartEndTime.VehicleRegNo);
        return (result != null);
    }

    public async Task<int> GetTotalDailyStartEndTimesByFAIdAsync(Guid assignedToFAId)
    {
        int total = 0;
        using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
        {
            cmd.CommandText = "SELECT dbo.fn_GetTotalOfAssignedJobCardsToFA(@assignedToFAId)";

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@assignedToFAId";
            param1.SqlDbType = SqlDbType.UniqueIdentifier;
            param1.Value = assignedToFAId;

            // pass parameter to the SQL Command
            cmd.Parameters.Add(param1);

            await _context.Database.OpenConnectionAsync();
            total = (int)await cmd.ExecuteScalarAsync();
            await _context.Database.CloseConnectionAsync();
        }

        return total;
    }

    #endregion

}