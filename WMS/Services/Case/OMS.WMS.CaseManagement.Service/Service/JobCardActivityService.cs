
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

public sealed class JobCardActivityService : IJobCardActivityService
{
    private readonly OMSWMSDbContext _context;
    private readonly IRepositoryService<JobCardActivity> _jobCardActivityRepository;
    private readonly IRepositoryService<JobCardActivityItem> _jobCardActivityItemRepository;
    private readonly IRepositoryService<Person> _personRepository;
    private readonly IEmailService _emailService;
    private readonly AppSettings _appSettingsConfig;



    public JobCardActivityService(OMSWMSDbContext context, IRepositoryService<JobCardActivity> jobCardActivityRepository, IRepositoryService<JobCardActivityItem> jobCardActivityItemRepository,
        IRepositoryService<Person> personRepository, IEmailService emailService, IOptions<AppSettings> appSettingsConfig)
    {
        _context = context;
        _jobCardActivityRepository = jobCardActivityRepository;
        _jobCardActivityItemRepository = jobCardActivityItemRepository;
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
    


    #endregion

}