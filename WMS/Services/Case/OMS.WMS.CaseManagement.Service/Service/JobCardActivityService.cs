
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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.CaseManagement.Service.Service;

public sealed class JobCardActivityService : IJobCardActivityService
{
    private readonly OMSWMSDbContext _context;
    private readonly IRepositoryService<JobCardActivity> _jobCardActivityRepository;
    private readonly IRepositoryService<JobCardActivityItem> _jobCardActivityItemRepository;
    private readonly IRepositoryService<JobCardActivityResponse> _jobCardActivityResponseRepository;
    private readonly IRepositoryService<JobCardActivityItemResponse> _jobCardActivityItemResponseRepository;
    private readonly IRepositoryService<Person> _personRepository;
    private readonly IEmailService _emailService;
    private readonly AppSettings _appSettingsConfig;



    public JobCardActivityService(OMSWMSDbContext context, IRepositoryService<JobCardActivity> jobCardActivityRepository, IRepositoryService<JobCardActivityItem> jobCardActivityItemRepository,
        IRepositoryService<JobCardActivityResponse> jobCardActivityResponseRepository, IRepositoryService<JobCardActivityItemResponse> jobCardActivityItemResponseRepository,
        IRepositoryService<Person> personRepository, IEmailService emailService, IOptions<AppSettings> appSettingsConfig)
    {
        _context = context;
        _jobCardActivityRepository = jobCardActivityRepository;
        _jobCardActivityItemRepository = jobCardActivityItemRepository;
        _jobCardActivityResponseRepository = jobCardActivityResponseRepository;
        _jobCardActivityItemResponseRepository = jobCardActivityItemResponseRepository;
        _personRepository = personRepository;
        _emailService = emailService;
        _appSettingsConfig = appSettingsConfig.Value;
    }

    #region Daily Start End Time

    
    public async Task<JobCardActivity?> GetJobCardActivityByIdAsync(Guid Id) 
        => await _jobCardActivityRepository.GetByKeyAsync(
                                    filter => filter.IsActive && filter.Id == Id,
                                    query => query.Include(e => e.JobCardType).Include(e => e.JobCardActivityItems).ThenInclude(e => e.JobCardActivitySection));

    public async Task<JobCardActivity?> GetJobCardActivityByJobCardTypeIdAsync(int Id)
        => await _jobCardActivityRepository.GetByKeyAsync(
                                    filter => filter.IsActive && filter.JobCardTypeId == Id,
                                    query => query.Include(e => e.JobCardType).Include(e => e.JobCardActivityItems).ThenInclude(e => e.JobCardActivitySection));

    public async Task<IEnumerable<JobCardActivityItem>> GetJobCardActivityItemsByJobCardActivityIdAsync(Guid Id)
      => await _jobCardActivityItemRepository.GetAsync(filter => filter.IsActive && filter.JobCardActivityId == Id,
                                    query => query.Include(e => e.JobCardActivity).Include(e => e.JobCardActivitySection));

    public async Task<bool> VerifyJobCardActivityResponseExistsAsync(Guid JobCardId, Guid JobCardActivityId)
    {
        var result = await _jobCardActivityResponseRepository.GetByKeyAsync(
                                    filter =>  filter.JobCardId == JobCardId && filter.JobCardActivityId == JobCardActivityId);
        return (result != null);
    }

    public async Task<JobCardActivityResponse> CreateJobCardActivityResponsesAsync(JobCardActivityResponseInputModel model)
    {
        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                //Add Job Card Activity Response
                await _context.JobCardActivityResponses.AddAsync(new JobCardActivityResponse { JobCardId = model.JobCardId, JobCardActivityId = model.JobCardActivityId, Created = model.Created, CreatedBy = model.CreatedBy });

                //Add Job Card Activity Item Responses
                foreach (var activityItemResponse in model.JobCardActivityItemResponses)
                {
                    await _context.JobCardActivityItemResponses.AddAsync(
                        new JobCardActivityItemResponse { Id = Guid.NewGuid(), JobCardId = model.JobCardId, JobCardActivityItemId = activityItemResponse.JobCardActivityItemId, ResponseValue = activityItemResponse.ResponseValue
                        ,Created = model.Created, CreatedBy = model.CreatedBy, IsActive = true, IsDeleted = false });
                }

                var countOfSavedEntities = await _context.SaveChangesAsync();
                await trans.CommitAsync();

                var result = await _jobCardActivityResponseRepository.GetByKeyAsync(
                                   filter => filter.JobCardId == model.JobCardId && filter.JobCardActivityId == model.JobCardActivityId,
                                   query => query.Include(e => e.JobCard).ThenInclude(e => e.JobCardActivityItemResponses));

                return result;
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync();
                throw;
            }
        }
    }

    public async Task<bool> UpdateJobCardActivityResponsesAsync(JobCardActivityResponseInputModel model)
    {
        bool updated = false;

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                foreach (var activityItemResponse in model.JobCardActivityItemResponses)
                {
                    var mappedResponse = activityItemResponse.Adapt<JobCardActivityItemResponse>();
                    _context.Entry(mappedResponse).State = EntityState.Modified;
                }          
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

    public async Task<IEnumerable<JobCardActivityItemResponse>> GetJobCardActivityItemResponsesByJobCardIdAsync(Guid Id)
      => await _jobCardActivityItemResponseRepository.GetAsync(filter => filter.IsActive && filter.JobCardId == Id,
                                    query => query.Include(e => e.JobCardActivityItem).Include(e => e.JobCardActivityItemResponseDocuments).ThenInclude(e => e.Document));

    #endregion

}