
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

public sealed class JobCardService : IJobCardService   
{
    private readonly OMSWMSDbContext _context;
    private readonly IRepositoryService<JobCard> _jobCardRepository;
    private readonly IRepositoryService<JobCardCaseDetail> _jobCardCaseDetailRepository;
    private readonly IRepositoryService<JobCardStatusChange> _jobCardStatusChangeRepository;
    private readonly IRepositoryService<JobCardOperatingTime> _jobCardOperatingTimeRepository;
    private readonly IRepositoryService<CRMCase> _crmCaseRepository;
    private readonly IRepositoryService<Address> _addressRepository;
    private readonly IRepositoryService<Person> _personRepository;
    private readonly IEmailService _emailService;
    private readonly AppSettings _appSettingsConfig;
    private readonly IRepositoryService<JobCardAudit> _repositoryAuditService;
    private readonly IRepositoryService<JobCardDocument> _jobCardDocumentRepository;



    public JobCardService(OMSWMSDbContext context, IRepositoryService<JobCard> jobCardRepository, IRepositoryService<JobCardCaseDetail> jobCardCaseDetailRepository,
        IRepositoryService<JobCardStatusChange> jobCardStatusChangeRepository, IRepositoryService<JobCardOperatingTime> jobCardOperatingTimeRepository,
        IRepositoryService<CRMCase> crmCaseRepository, IRepositoryService<Address> addressRepository,
        IRepositoryService<Person> personRepository, IEmailService emailService, IOptions<AppSettings> appSettingsConfig, IRepositoryService<JobCardAudit> repositoryAuditService,
        IRepositoryService<JobCardDocument> jobCardDocumentRepository)
    {
        _context = context;
        _jobCardRepository = jobCardRepository;
        _jobCardCaseDetailRepository = jobCardCaseDetailRepository;
        _jobCardStatusChangeRepository = jobCardStatusChangeRepository;
        _jobCardOperatingTimeRepository = jobCardOperatingTimeRepository;
        _crmCaseRepository = crmCaseRepository;
        _addressRepository = addressRepository;
        _personRepository = personRepository;
        _emailService = emailService;
        _appSettingsConfig = appSettingsConfig.Value;
        _repositoryAuditService = repositoryAuditService;
        _jobCardDocumentRepository = jobCardDocumentRepository;
    }

    #region JobCard 
    public async Task<SpResponse> CreateJobCardAsync(JobCard jobCard)
    {
        jobCard.Id = Guid.NewGuid();
        jobCard.IsActive = true;
        jobCard.CurrentStatusId = (jobCard.AssignedToId != null) ? (int)JobCardStatusEnum.Assigned : (int)JobCardStatusEnum.Arrived;
        jobCard.Created = DateTimeOffset.Now;
        jobCard.Modified = DateTimeOffset.Now;


        var result = await _jobCardRepository.CreateAsync(jobCard);
        if (result == 1)
        {
            var crmCase = await _crmCaseRepository.GetByKeyAsync(c => c.Id == jobCard.CRMCaseId, query => 
            query.Include(e => e.CompanyContactPerson)
                    .ThenInclude(e => e.ContactDetails)
                    .Include(e => e.Company).ThenInclude(e => e.RetailerProfile)
                    .Include(e => e.CRMCaseAssignedToTeam)
                    .ThenInclude(e => e.CRMTeam)
                    .Include(e => e.CompanyAddress)
                    .Include(e => e.CRMCaseProblemType));

            var address = crmCase.CompanyAddress;

            if (crmCase != null)
            {
                var jobCardCaseDetail = new JobCardCaseDetail
                {
                  JobCardId = jobCard.Id,
                  RetailerId = crmCase.Company?.RetailerProfile?.RetailerId,
                  ReferenceNo = crmCase.ReferenceNo,
                  CustReferenceNo = crmCase.CustReferenceNo,
                  RouteNumber = string.Empty,
                  Description = crmCase.Description,
                  ProblemDetail = crmCase.ProblemDetail,
                  SalesRegionName = string.Empty,
                  TeamName = (crmCase.CRMCaseAssignedToTeam != null)? crmCase.CRMCaseAssignedToTeam?.CRMTeam.Description : string.Empty,
                  ProblemShortDescription = (crmCase.CRMCaseProblemType != null) ? crmCase.CRMCaseProblemType.Code : string.Empty,
                  ProblemTypeId = crmCase.CRMCaseProblemTypeId,
                  ProblemDescription = (crmCase.CRMCaseProblemType != null) ? crmCase.CRMCaseProblemType.Description : string.Empty,
                  CompanyName = (crmCase.Company != null)? crmCase.Company.CompanyName : string.Empty,
                  ContactName = (crmCase.CompanyContactPerson != null)? crmCase.CompanyContactPerson.FirstName + ' ' + crmCase.CompanyContactPerson.Surname : string.Empty,
                  ContactNumber = (crmCase.CompanyContactPerson != null) ? ((crmCase.CompanyContactPerson.ContactDetails.Count > 0)? ((crmCase.CompanyContactPerson.ContactDetails.FirstOrDefault(c => c.IsPrimary)?.ContactValue !=null)? crmCase.CompanyContactPerson.ContactDetails.FirstOrDefault(c => c.IsPrimary).ContactValue : crmCase.CompanyContactPerson.ContactDetails.FirstOrDefault().ContactValue) : string.Empty) : string.Empty,
                  AddressRegionId = (address != null)? address.RegionId : Guid.Empty,
                  AddressLine1 = (address != null) ? address.Line1 : string.Empty,
                  AddressLine2 = (address != null) ? address.Line2 : string.Empty,
                  AddressLine3 = (address != null) ? address.Line3 : string.Empty,
                  AddressLine4 = (address != null) ? address.Line4 : string.Empty,
                  AddressPostalCode = (address != null) ? address.PostalCode : string.Empty,
                  AddressCity = (address != null) ? address.City : string.Empty,
                  GPSCoOrdinates = (address != null) ? address.GPSCoOrdinates : string.Empty
                };

                _ = await _jobCardCaseDetailRepository.InsertAsync(jobCardCaseDetail);
            }

            //Add Initial Audit Record

            var jobCardAudit = jobCard.Adapt<JobCardAudit>();
            jobCardAudit.CurrentStatus = null;
            jobCardAudit.AssignedTo = null;
            jobCardAudit.HistoryId = Guid.NewGuid();
            jobCardAudit.VersionId = 1;
            _context.JobCardAudits.Add(jobCardAudit);

            var statusChange = new JobCardStatusChange
            {
                IsActive = true,
                JobCardId = jobCard.Id,
                JobCardStatusId = jobCard.CurrentStatusId,
                SortId = 1,
                Created = jobCard.Created,
                CreatedBy = jobCard.CreatedBy,
                Modified = jobCard.Modified,
                ModifiedBy = jobCard.ModifiedBy,
                AssignedToId = jobCard.AssignedToId
            };

            _ = await _jobCardStatusChangeRepository.InsertAsync(statusChange);


            if (jobCard.AssignedToId != null)
            {
                var assignedPerson = await _personRepository.GetByKeyAsync(c=> c.Id == jobCard.AssignedToId.Value);
                if (assignedPerson != null)
                {
                    if (assignedPerson.EmailAddress != null)
                    {
                        if (_appSettingsConfig.SendNotification == true)
                        {
                            var mailResult = await _emailService.SendEmail(new Email.Data.SingleEmailModel()
                            {
                                ToRecipient = assignedPerson.EmailAddress,
                                Subject = "Job Card Assigned To FA",
                                //Body = "<b>OMS Job Card:</b>" + "</br> " + "Reference No: " + crmCase.ReferenceNo + "</br> " + "Customer Reference No: " + crmCase.CustReferenceNo + "</br> " + "Description: " + crmCase.Description + "</br> "
                                //+ "Problem Detail: " + crmCase.ProblemDetail + "</br> " + "Date Created: " + jobCard.Created.ToString() + "</br> " + "Assigned To: " + assignedPerson.FirstName + " " + assignedPerson.Surname

                            }, new Email.Data.EmailDataModel()
                            {
                                ReferenceNo = crmCase.ReferenceNo,
                                CaseReferenceNo = crmCase.ReferenceNo,
                                CaseId = crmCase.Id.ToString(),
                                Description = crmCase.Description,
                                ProblemDetail = crmCase.ProblemDetail,
                                DateLogged = jobCard.Created.ToString(),
                                AssignedTeam = assignedPerson.FirstName + " " + assignedPerson.Surname,
                                JobCardId = jobCard.Id.ToString(),
                                TemplateName = "CRMCaseJobCardAssignedToFA",
                                WebsiteLink = _appSettingsConfig.WebsiteUrl,
                                JobLink = _appSettingsConfig.WebsiteUrl + "/job-cards/" + jobCard.Id.ToString() + "/details",
                                TemplatePath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.EmailNotificationTemplatesPath,
                                LogoPath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.ImagesPath
                            });
                        }
                    }
                }
            }
        }
        else
        {
            throw new InvalidDataException("Job Card could not be added, insert failed!");
        }

        return result.GetSpCreateResponse<JobCard>(jobCard);
    }

    public async Task<SpResponse> UpdateJobCardAsync(JobCard jobCard)  
    {
        bool assignmentChanged = false;
        jobCard.Modified = DateTimeOffset.Now;

        int crmJobCardVersionId = 0;
        using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
        {
            cmd.CommandText = "SELECT dbo.fn_NextJobCardAuditVersionId(@id)";

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@id";
            param1.SqlDbType = SqlDbType.UniqueIdentifier;
            param1.Value = jobCard.Id;

            // pass parameter to the SQL Command
            cmd.Parameters.Add(param1);

            await _context.Database.OpenConnectionAsync();
            crmJobCardVersionId = (int)await cmd.ExecuteScalarAsync();
            await _context.Database.CloseConnectionAsync();
        }

        var jobCardAudit = jobCard.Adapt<JobCardAudit>();
        jobCardAudit.CurrentStatus = null;
        jobCardAudit.AssignedTo = null;
        jobCardAudit.HistoryId = Guid.NewGuid();
        jobCardAudit.VersionId = crmJobCardVersionId;

        _context.JobCardAudits.Add(jobCardAudit);

        var result = await _jobCardRepository.UpdateEntityAsync(jobCard);

        var savedJobCard = await _context.JobCards.AsNoTracking().Include(c => c.AssignedTo).AsNoTracking().Include(c => c.JobCardCaseDetail).AsNoTracking().Include(c => c.CurrentStatus).AsNoTracking().Include(c => c.JobCardType).AsNoTracking().FirstOrDefaultAsync(c => c.Id == jobCard.Id);
        if (savedJobCard.AssignedToId != jobCard.AssignedToId)
        {
            assignmentChanged = true;
        }

        if (assignmentChanged)
        {
            if (jobCard.AssignedToId != null)
            {
                var assignedPerson = await _personRepository.GetByKeyAsync(c => c.Id == jobCard.AssignedToId.Value);
                if (assignedPerson != null)
                {
                    if (assignedPerson.EmailAddress != null)
                    {
                        if (_appSettingsConfig.SendNotification == true)
                        {
                            var mailResult = await _emailService.SendEmail(new Email.Data.SingleEmailModel()
                            {
                                ToRecipient = assignedPerson.EmailAddress,
                                Subject = "Job Card Assigned To FA",
                                //Body = "<b>OMS Job Card:</b>" + "</br> " + "Reference No: " + savedJobCard.JobCardCaseDetail.ReferenceNo + "</br> " + "Customer Reference No: " + savedJobCard.JobCardCaseDetail.CustReferenceNo + "</br> " + "Description: " + savedJobCard.JobCardCaseDetail.Description + "</br> "
                                //+ "Problem Detail: " + savedJobCard.JobCardCaseDetail.ProblemDetail + "</br> " + "Date Created: " + savedJobCard.Created.ToString() + "</br> " + "Assigned To: " + assignedPerson.FirstName + " " + assignedPerson.Surname

                            }, new Email.Data.EmailDataModel()
                            {
                                ReferenceNo = savedJobCard.JobCardCaseDetail.ReferenceNo,
                                CaseReferenceNo = savedJobCard.JobCardCaseDetail.ReferenceNo,
                                Description = savedJobCard.JobCardCaseDetail.Description,
                                ProblemDetail = savedJobCard.JobCardCaseDetail.ProblemDetail,
                                DateLogged = savedJobCard.Created.ToString(),
                                AssignedTeam = assignedPerson.FirstName + " " + assignedPerson.Surname,
                                JobCardId = savedJobCard.Id.ToString(),
                                TemplateName = "CRMCaseJobCardAssignedToFA",
                                WebsiteLink = _appSettingsConfig.WebsiteUrl,
                                JobLink = _appSettingsConfig.WebsiteUrl + "/job-cards/" + savedJobCard.Id.ToString() + "/details",
                                TemplatePath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.EmailNotificationTemplatesPath,
                                LogoPath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.ImagesPath
                            });
                        }
                    }
                }
            }
        }

        return result.GetSpUpdateResponse<JobCard>();
    }
    public async Task<SpResponse> DeleteJobCardAsync(JobCard jobCard) 
    {
        var result = await _jobCardRepository.UpdateEntityAsync(jobCard);
        return result.GetSpDeleteResponse<JobCard>();
    }

    public async Task<JobCard?> GetJobCardAsync(Guid jobCardId) 
        => await _jobCardRepository.GetOneAsync(
                                    filter => filter.IsActive && filter.Id == jobCardId);    
    
    public async Task<JobCard?> GetJobCardById(Guid jobCardId) 
        => await _jobCardRepository.GetByKeyAsync(
                                    filter => filter.IsActive && filter.Id == jobCardId,
                                    query => query.Include(e => e.CRMCase)
                                                .Include(e => e.CurrentStatus)
                                                .Include(e => e.JobCardCaseDetail)
                                                .Include(e => e.JobCardType)
                                                .Include(e => e.JobCardResolutionType1)
                                                .Include(e => e.JobCardResolutionType2)
                                                .Include(e => e.JobCardResolutionType3)
                                                .Include(e => e.JobCardStatusChanges).ThenInclude(e => e.AssignedTo)
                                                .Include(e => e.JobCardStatusChanges).ThenInclude(e => e.JobCardStatus)
                                                .Include(e => e.JobCardOperatingTimes).ThenInclude(e => e.JobCardStatus));

    public async Task<JobCard?> GetJobCardByIdAsync(Guid jobCardId)
    {
        return await _context.JobCards.AsNoTracking().Include(e => e.CRMCase)
                                                     .Include(e => e.CurrentStatus)
                                                     .Include(e => e.JobCardCaseDetail)
                                                     .Include(e => e.JobCardType)
                                                     .Include(e => e.JobCardResolutionType1)
                                                     .Include(e => e.JobCardResolutionType2)
                                                     .Include(e => e.JobCardResolutionType3)
                                                     .Include(e => e.JobCardStatusChanges)
                                                     .Include(e => e.JobCardOperatingTimes).ThenInclude(e => e.JobCardStatus)
                                                     .Where(c => c.Id == jobCardId).FirstOrDefaultAsync();
    }

    public async Task<PageData<JobCard>> GetJobCardsByFilterAsync(GetJobCardByFiltersInputModel filters) 
    {
        Expression<Func<JobCard, bool>> filter = p => (!p.IsDeleted && p.IsActive);

        if (filters.CurrentStatusIds.IsNotNullOrEmpty())
        {
            var jobCardStatusIdsArray = filters.CurrentStatusIds.Split(',').Select(int.Parse);
            filter = filter.And(p => jobCardStatusIdsArray.Contains(p.CurrentStatusId)); 
        }
        if (filters.JobCardTypeIds.IsNotNullOrEmpty())
        {
            var jobCardTypeIdsArray = filters.JobCardTypeIds.Split(',').Select(int.Parse);
            filter = filter.And(p => jobCardTypeIdsArray.Contains(p.JobCardTypeId)); 
        }
        if (filters.AssignedToId.IsNotNullOrEmpty())
        {
            filter = filter.And(p => p.AssignedToId == filters.AssignedToId);
        }
        if (filters.Search.IsNotNullOrEmpty())
        {
            filter = filter.And(p => p.Id.ToString().Contains(filters.Search));
        }

        // Include related entities in the query
        return await _jobCardRepository.GetPagedAsync(
            pagination: new BuildingBlocks.Domain.Models.PaginationModel { Page = filters.PageNumber, PageSize = filters.PageSize },
            filter,
            includeFunc: query => query.Include(e => e.CRMCase)
                                    .Include(e => e.CurrentStatus)
                                    .Include(e => e.JobCardCaseDetail)
                                    .Include(e => e.JobCardType)
                                    .Include(e => e.JobCardStatusChanges)
                                    .Include(e => e.JobCardOperatingTimes),
            orderBy: "Created");
    }

    public async Task<PageData<JobCard>> GetJobCardsForExportByFilterAsync(JobCardCsvExportInputModel filters)
    {
        Expression<Func<JobCard, bool>> filter = p => (!p.IsDeleted && p.IsActive);

        if (filters.CurrentStatusIds.IsNotNullOrEmpty())
        {
            var jobCardStatusIdsArray = filters.CurrentStatusIds.Split(',').Select(int.Parse);
            filter = filter.And(p => jobCardStatusIdsArray.Contains(p.CurrentStatusId));
        }
        if (filters.JobCardTypeIds.IsNotNullOrEmpty())
        {
            var jobCardTypeIdsArray = filters.JobCardTypeIds.Split(',').Select(int.Parse);
            filter = filter.And(p => jobCardTypeIdsArray.Contains(p.JobCardTypeId));
        }
        if (filters.IsActive.IsNotNull())
        {
            filter = filter.And(p => p.IsActive == filters.IsActive);
        }

        return await _jobCardRepository.GetPagedAsync(
                                new BuildingBlocks.Domain.Models.PaginationModel { Page = filters.PageNumber, PageSize = filters.PageSize },
                                filter: filter,
                                includeFunc: query => query.Include(e => e.CRMCase)
                                                            .Include(e => e.CurrentStatus)
                                                            .Include(e => e.JobCardCaseDetail)
                                                            .Include(e => e.JobCardType),
                                orderBy: "Created");
    }

    public async Task<PageData<JobCard>> GetJobCardsAsync(PaginationModel Pagination, Filters.GetJobCardsFilter filter, CancellationToken token = default)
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

            if (!string.IsNullOrEmpty(filter.IDNumber))
            {
                var people = await _personRepository.GetAsync(c => c.IDNumber.Contains(filter.IDNumber));
                if (people != null)
                {
                    foreach (var personId in people.Select(p => p.Id).ToList())
                    {
                        if (!listOfPersonIds.Contains(personId))
                        {
                            listOfPersonIds.Add(personId);
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(filter.PassportNumber))
            {
                var people = await _personRepository.GetAsync(c => c.PassportNumber.Contains(filter.PassportNumber));
                if (people != null)
                {
                    foreach (var personId in people.Select(p => p.Id).ToList())
                    {
                        if (!listOfPersonIds.Contains(personId))
                        {
                            listOfPersonIds.Add(personId);
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(filter.EmployeeNumber))
            {
                var people = await _personRepository.GetAsync(c => c.EmployeeNumber.Contains(filter.EmployeeNumber));
                if (people != null)
                {
                    foreach (var personId in people.Select(p => p.Id).ToList())
                    {
                        if (!listOfPersonIds.Contains(personId))
                        {
                            listOfPersonIds.Add(personId);
                        }
                    }
                }
            }
        }

        Expression<Func<JobCard, bool>> query_filter = BuildFilterParams(filter, listOfPersonIds);
        return await _jobCardRepository.GetPagedAsync(
                                Pagination, query_filter,
                                query => query.Include(e => e.CRMCase)
                                              .Include(e => e.JobCardCaseDetail)
                                              .Include(e => e.JobCardApprovals)
                                              .Include(e => e.JobCardStatusChanges)
                                              .Include(e => e.JobCardType)
                                              .Include(e => e.CurrentStatus)
                                              .Include(e => e.JobCardOperatingTimes).ThenInclude(a => a.JobCardStatus)
                                              .Include(e => e.AssignedTo),
                                ((Pagination.SortBy != string.Empty) ? Pagination.SortBy : "Created|desc"), token);
    }

    private static Expression<Func<JobCard, bool>> BuildFilterParams(GetJobCardsFilter filter, List<Guid> listOfPersonIds)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<JobCard, bool>> predicate = e => true;

        if (filter.CrmCaseId.HasValue && filter.CrmCaseId.Value != Guid.Empty)
            predicate = predicate.And(e => e.CRMCaseId == filter.CrmCaseId.Value);

        if (filter.CurrentStatusId.HasValue && filter.CurrentStatusId > 0)
        {
            predicate = predicate.And(e => e.CurrentStatusId == filter.CurrentStatusId.Value);
        }
        if (filter.IsActive.IsNotNull() && filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }
        if (filter.IsDeleted.IsNotNull() && filter.IsDeleted.HasValue)
        {
            predicate = predicate.And(e => e.IsDeleted == filter.IsDeleted.Value);
        }

        if (filter.JobCardTypeId.HasValue && filter.JobCardTypeId > 0)
        {
            predicate = predicate.And(e => e.JobCardTypeId == filter.JobCardTypeId.Value);
        }

        if (!string.IsNullOrEmpty(filter.CrmCaseDescription))
        {
            predicate = predicate.And(e => e.CRMCase.Description.Contains(filter.CrmCaseDescription));
        }

        if (!string.IsNullOrEmpty(filter.Description))
        {
            predicate = predicate.And(e => e.JobCardCaseDetail.Description.Contains(filter.Description));
        }


        if (!string.IsNullOrEmpty(filter.CompanyCKRegNo))
        {
            predicate = predicate.And(e => e.CRMCase.Company.CKRegNo.Contains(filter.CompanyCKRegNo));
        }

        if (!string.IsNullOrEmpty(filter.CompanyName))
        {
            predicate = predicate.And(e => e.CRMCase.Company.CompanyName.Contains(filter.CompanyName));
        }

        if (filter.CRMCaseTypeId != null && filter.CRMCaseTypeId.HasValue)
        {
            predicate = predicate.And(e => e.CRMCase.CRMCaseTypeId == filter.CRMCaseTypeId.Value);
        }

        if (filter.CRMCaseStatusId != null && filter.CRMCaseStatusId.HasValue)
        {
            predicate = predicate.And(e => e.CRMCase.CRMCaseStatusId == filter.CRMCaseStatusId.Value);
        }

        if (filter.CRMCaseServiceTypeId != null && filter.CRMCaseServiceTypeId.HasValue)
        {
            predicate = predicate.And(e => e.CRMCase.CRMCaseServiceTypeId == filter.CRMCaseServiceTypeId.Value);
        }

        if (filter.CRMCaseRequestTypeId != null && filter.CRMCaseRequestTypeId.HasValue)
        {
            predicate = predicate.And(e => e.CRMCase.CRMCaseRequestTypeId == filter.CRMCaseRequestTypeId.Value);
        }

        if (filter.CRMCaseCategoryId != null && filter.CRMCaseCategoryId.HasValue)
        {
            predicate = predicate.And(e => e.CRMCase.CRMCaseCategoryId == filter.CRMCaseCategoryId.Value);
        }

        if (!string.IsNullOrEmpty(filter.CRMReferenceNo))
        {
            predicate = predicate.And(e => e.CRMCase.ReferenceNo.Contains(filter.CRMReferenceNo));
        }

        if (!string.IsNullOrEmpty(filter.CRMCustReferenceNo))
        {
            predicate = predicate.And(e => e.CRMCase.CustReferenceNo.Contains(filter.CRMCustReferenceNo));
        }

        if (!string.IsNullOrEmpty(filter.FirstName) || !string.IsNullOrEmpty(filter.Surname) || !string.IsNullOrEmpty(filter.IDNumber)
            || !string.IsNullOrEmpty(filter.PassportNumber) || !string.IsNullOrEmpty(filter.EmployeeNumber))
        {
            if (listOfPersonIds != null && listOfPersonIds.Count > 0)
            {
                predicate = predicate.And(e => listOfPersonIds.Contains(e.AssignedToId.Value));
            }
        }

        if (filter.AssignedToId.HasValue && filter.AssignedToId.Value != Guid.Empty)
            predicate = predicate.And(e => e.AssignedToId == filter.AssignedToId.Value);

        return predicate;
    }

    public async Task<SpResponse> CreateJobCardOperatingTimeAsync(JobCardOperatingTime operatingTime, Guid createdBy)
    {
        operatingTime.Id = Guid.NewGuid();
        var result = await _jobCardOperatingTimeRepository.CreateAsync(operatingTime);
        var jobCard = await _jobCardRepository.GetByKeyAsync(c => c.Id == operatingTime.JobCardId);


        if (jobCard != null)
        {
            jobCard.CurrentStatusId = operatingTime.JobCardStatusId;
            jobCard.Modified = DateTimeOffset.Now;
            jobCard.ModifiedBy = createdBy;
            var statusUpdateResult = await _jobCardRepository.UpdateEntityAsync(jobCard);
        }

        int crmJobCardVersionId = 0;
        using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
        {
            cmd.CommandText = "SELECT dbo.fn_NextJobCardAuditVersionId(@id)";

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@id";
            param1.SqlDbType = SqlDbType.UniqueIdentifier;
            param1.Value = jobCard.Id;

            // pass parameter to the SQL Command
            cmd.Parameters.Add(param1);

            await _context.Database.OpenConnectionAsync();
            crmJobCardVersionId = (int)await cmd.ExecuteScalarAsync();
            await _context.Database.CloseConnectionAsync();
        }

        var jobCardAudit = jobCard.Adapt<JobCardAudit>();
        jobCardAudit.CurrentStatus = null;
        jobCardAudit.AssignedTo = null;
        jobCardAudit.HistoryId = Guid.NewGuid();
        jobCardAudit.VersionId = crmJobCardVersionId;
        jobCardAudit.Modified = jobCard.Modified;

        _context.JobCardAudits.Add(jobCardAudit);

        var statusChange = new JobCardStatusChange
        {
            IsActive = true,
            JobCardId = operatingTime.JobCardId,
            JobCardStatusId = operatingTime.JobCardStatusId,
            SortId = 1,
            Created = jobCard.Modified.Value,
            CreatedBy = createdBy,
            Modified = jobCard.Modified,
            ModifiedBy = createdBy,
        };

        _ = await _jobCardStatusChangeRepository.InsertAsync(statusChange);

        return result.GetSpCreateResponse<JobCardOperatingTime>(operatingTime);
    }

    public async Task<SpResponse> UpdateJobCardOperatingTimeAsync(JobCardOperatingTime operatingTime)
    {
        var result = await _jobCardOperatingTimeRepository.UpdateEntityAsync(operatingTime);

        return result.GetSpUpdateResponse<JobCardOperatingTime>();
    }

    public async Task<JobCardOperatingTime?> GetJobCardOperatingTimeByIdAsync(Guid jobCardOperatingTimeId)
        => await _jobCardOperatingTimeRepository.GetByKeyAsync(
                                    filter =>  filter.Id == jobCardOperatingTimeId,
                                    query => query.Include(e => e.JobCard)
                                                .Include(e => e.JobCardStatus));

    public async Task<bool> UpdateCRMCaseJobCardsByCRMCaseIdAndReAssignedToFAId(Guid crmCaseId, Guid ReAssignedToFAId)
    {
       bool updated = false;
       var jobCards = await _context.JobCards.AsNoTracking().Where(c=> c.CRMCaseId == crmCaseId).ToListAsync();

        foreach (var jobCard in jobCards)
        {
            jobCard.AssignedToId = ReAssignedToFAId;
            updated = await _jobCardRepository.UpdateEntityAsync(jobCard);
        }

        return updated;
    }

    public async Task<IEnumerable<JobCard>> GetJobCardsByCRMCaseIdAsync(Guid crmCaseId)
    {
        return await _context.JobCards.AsNoTracking().Where(c => c.CRMCaseId == crmCaseId).ToListAsync();
    }

    public async Task<IEnumerable<JobCardAudit>> GetJobCardAuditByIdAsync(Guid jobCardId)
    {
        return await _repositoryAuditService.GetAsync(filter: e => e.Id == jobCardId, includeFunc: query => query.ExtendJobCardAuditIncludes());
    }

    public async Task<IEnumerable<JobCardStatusChange>> GetJobCardStatusChangesByIdAsync(Guid jobCardId)
    {
        return await _jobCardStatusChangeRepository.GetAsync(filter: e => e.JobCardId == jobCardId, includeFunc: query => query.ExtendJobCardStatusChangeIncludes(), orderBy: e => e.Created);
    }

    public async Task<IEnumerable<JobCardAuditWithStatusChangesResponse>> GetJobCardAuditWithStatusChangesByIdAsync(Guid jobCardId)
    {
        var defaultJobCard = await _context.JobCardAudits.AsNoTracking().Include(c => c.AssignedTo).FirstOrDefaultAsync(c => c.Id == jobCardId);
        var data = await (from jcStatusChange in _context.JobCardStatusChanges.Include(c => c.JobCardStatus).Include(c => c.AssignedTo)
                          where jcStatusChange.JobCardId == jobCardId
                          select new JobCardAuditWithStatusChangesResponse { JobCardAudit = (defaultJobCard != null)? defaultJobCard : new JobCardAudit(), JobCardStatusChange = jcStatusChange }
                       ).ToListAsync();

        foreach(var audit in data)
        {
            if (audit.JobCardStatusChange?.AssignedTo == null)
            {
                audit.JobCardStatusChange.AssignedTo = audit.JobCardAudit.AssignedTo;
                audit.JobCardStatusChange.AssignedToId = audit.JobCardAudit.AssignedToId;
            }
        }

        return data;
    }

    public async Task<int> GetTotalAssignedJobCardsToFAByIdAsync(Guid assignedToFAId)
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

    public async Task<bool> VerifyCanStartNewJobCardAsync(Guid assignedToFAId)
    {
        //******exclude Delayed, Complete, Assigned, Cancelled and Closed Statuses******

        var exclusionStatusCodes = new string[] { "DLY", "CMP", "ASS", "CNC", "CLS" };
        bool canStart = false;
        var jobCardCount = await _context.JobCards.AsNoTracking().Where(c => c.AssignedToId == assignedToFAId && !exclusionStatusCodes.Contains(c.CurrentStatus.Code)).CountAsync();
        if (jobCardCount == 0)
        {
            canStart = true;
        }
        return canStart;
    }

    public async Task<IEnumerable<JobCardDocument>> GetAllJobCardDocumentsById(Guid jobCardId)
    {
        return await _jobCardDocumentRepository.GetAsync(filter: e => e.JobCardId == jobCardId, includeFunc: query => query.ExtendJobCardDocumentIncludes());
    }

    #endregion

}