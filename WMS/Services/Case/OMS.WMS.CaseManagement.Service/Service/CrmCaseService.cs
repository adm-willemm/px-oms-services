
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Infrastructure.Extensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.Extensions.Options;
using OMS.WMS.CaseManagement.Service.Contract;
using OMS.WMS.CaseManagement.Service.Filters;
using OMS.WMS.Data;
using OMS.WMS.Email.Service.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.Intrinsics.Arm;

namespace OMS.WMS.CaseManagement.Service.Service;

public sealed class CRMCaseService : ICRMCaseService
{
    private readonly OMSWMSDbContext _context;
    private readonly IRepositoryService<CRMCase> _caseRepository;
    private readonly IRepositoryService<CRMCaseAssignedToTeam> _caseAssignedToTeamRepository;
    private readonly IRepositoryService<CRMCaseAssignedToUser> _caseAssignedToUserRepository;
    private readonly IRepositoryService<CRMCaseStatusChange> _caseStatusChangeRepository;
    private readonly IRepositoryService<CRMCaseDocument> _caseDocumentRepository;
    private readonly IRepositoryService<Person> _personRepository;
    private readonly IEmailService _emailService;
    private readonly IRepositoryService<CRMTeam> _crmTeamRepository;
    private readonly AppSettings _appSettingsConfig;
    private readonly IRepositoryService<JobCard> _jobCardRepository;
    private readonly IRepositoryService<JobCardCaseDetail> _jobCardCaseDetailRepository;
    private readonly IRepositoryService<JobCardStatusChange> _jobCardStatusChangeRepository;

    public CRMCaseService(OMSWMSDbContext context, IRepositoryService<CRMCase> caseRepository, 
        IRepositoryService<CRMCaseAssignedToTeam> caseAssignedToTeamRepository, 
        IRepositoryService<CRMCaseAssignedToUser> caseAssignedToUserRepository, 
        IRepositoryService<CRMCaseStatusChange> caseStatusChangeRepository,
        IRepositoryService<CRMCaseDocument> caseDocumentRepository,
        IRepositoryService<Person> personRepository,
        IEmailService emailService,
        IRepositoryService<CRMTeam> crmTeamRepository,
        IOptions<AppSettings> appSettingsConfig,
        IRepositoryService<JobCard> jobCardRepository, IRepositoryService<JobCardCaseDetail> jobCardCaseDetailRepository,
        IRepositoryService<JobCardStatusChange> jobCardStatusChangeRepository)
    {
        _context = context;
        _caseRepository = caseRepository;
        _caseAssignedToTeamRepository = caseAssignedToTeamRepository;
        _caseAssignedToUserRepository = caseAssignedToUserRepository;
        _caseStatusChangeRepository = caseStatusChangeRepository;
        _caseDocumentRepository = caseDocumentRepository;
        _personRepository = personRepository;
        _emailService = emailService;
        _crmTeamRepository = crmTeamRepository;
        _appSettingsConfig = appSettingsConfig.Value;
        _jobCardRepository = jobCardRepository;
        _jobCardCaseDetailRepository = jobCardCaseDetailRepository;
        _jobCardStatusChangeRepository = jobCardStatusChangeRepository;

    }

    #region Case
    public async Task<SpResponse> CreateCaseAsync(CRMCase crmCase)
    {
        //Add Initial Audit Record
        var crmCaseAudit = crmCase.Adapt<CRMCaseAudit>();
        crmCaseAudit.HistoryId = Guid.NewGuid();
        crmCaseAudit.VersionId = 1;
        _context.CRMCaseAudits.Add(crmCaseAudit);

        var result = await _caseRepository.CreateAsync(crmCase);     

        return result.GetSpCreateResponse<CRMCase>();
    }

    public async Task<CRMCase> CreateCase(CRMCase crmCase)
    {
        if (crmCase == null)
            throw new ArgumentNullException(nameof(crmCase));


        if (crmCase.IsCallCenterCRMCase)
        {
            if (crmCase.IsResolved)
            {
                var caseStatus = await _context.CRMCaseStatuses.Where(c => c.Code == "RES").FirstOrDefaultAsync();
                crmCase.CRMCaseStatusId = caseStatus?.Id;
            }

            //Get Default CRM Team from the Channel for case assignment
            //********************************************************

            var caseChannel = await _context.CRMCaseChannels.Where(c => c.Id == crmCase.CRMCaseChannelId).FirstOrDefaultAsync();
            var detaultTeam = await _crmTeamRepository.GetByKeyAsync(c => c.Id == caseChannel.DefaultCRMTeamId.GetValueOrDefault());

            if (detaultTeam != null)
            {
                crmCase.CRMCaseAssignedToTeam = new CRMCaseAssignedToTeam() { CRMCaseId = crmCase.Id, CRMTeamId = detaultTeam.Id };
            }
        }
        
        crmCase.IsActive = true;
        crmCase.Created = DateTimeOffset.Now;
        crmCase.Modified = DateTimeOffset.Now;

        if (crmCase.CRMCaseAssignedToTeam != null)
            crmCase.CRMCaseAssignedToTeam.Created = DateTimeOffset.Now;

            await _context.CRMCases.AddAsync(crmCase);

        //Add Initial Audit Record
        var crmCaseAudit = crmCase.Adapt<CRMCaseAudit>();
        crmCaseAudit.HistoryId = Guid.NewGuid();
        crmCaseAudit.VersionId = 1;
        _context.CRMCaseAudits.Add(crmCaseAudit);

        await _context.SaveChangesAsync();

        if (crmCase.CRMCaseAssignedToTeam != null)
        {
            var assignedteam = await _crmTeamRepository.GetByKeyAsync(c=> c.Id == crmCase.CRMCaseAssignedToTeam.CRMTeamId);
            if (assignedteam != null)
            {
                if (assignedteam.Email != null)
                {
                    if (_appSettingsConfig.SendNotification == true)
                    {
                        var result = await _emailService.SendEmail(new Email.Data.SingleEmailModel()
                        {
                            ToRecipient = assignedteam.Email,
                            Subject = "Case Assigned To Team" //,
                                                              //Body = "<b>OMS CRM Case:</b>" + "</br> " + "Case Reference No: " + crmCase.ReferenceNo + "</br> " + "Description: " + crmCase.Description + "</br> " + "Problem Detail: " + crmCase.ProblemDetail + "</br> " + "Date Created: " + crmCase.Created.ToString()
                                                              //+ "</br> " + "Assigned Team: " + assignedteam.Description + "</br> "

                        }, new Email.Data.EmailDataModel()
                        {
                            CaseReferenceNo = crmCase.ReferenceNo,
                            CaseId = crmCase.Id.ToString(),
                            Description = crmCase.Description,
                            ProblemDetail = crmCase.ProblemDetail,
                            DateLogged = crmCase.Created.ToString(),
                            AssignedTeam = assignedteam.Description,
                            TemplateName = "CRMCaseAssignedToTeam",
                            WebsiteLink = _appSettingsConfig.WebsiteUrl,
                            CaseLink = (crmCase.IsCallCenterCRMCase == false) ? _appSettingsConfig.WebsiteUrl + "/crm-cases/" + crmCase.Id.ToString() + "/details" :
                                        _appSettingsConfig.WebsiteUrl + "/call-center-service-cases/" + crmCase.Id.ToString() + "/details",
                            TemplatePath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.EmailNotificationTemplatesPath,
                            LogoPath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.ImagesPath
                        });
                    }
                }
            }
        }

        return crmCase;
    }

    public async Task<bool> UpdateCaseAsync(CRMCase crmCase)
    {
        if (crmCase == null)
            throw new ArgumentNullException(nameof(crmCase));

        crmCase.Modified = DateTimeOffset.Now;
        _context.CRMCases.Update(crmCase);

        int crmCaseVersionId = 0;
        using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
        {
            cmd.CommandText = "SELECT dbo.fn_NextCRMCaseAuditVersionId(@id)";

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@id";
            param1.SqlDbType = SqlDbType.UniqueIdentifier;
            param1.Value = crmCase.Id;

            // pass parameter to the SQL Command
            cmd.Parameters.Add(param1);

            await _context.Database.OpenConnectionAsync();
            crmCaseVersionId = (int)await cmd.ExecuteScalarAsync();
            await _context.Database.CloseConnectionAsync();
        }

        var crmCaseAudit = crmCase.Adapt<CRMCaseAudit>();
        crmCaseAudit.HistoryId = Guid.NewGuid();
        crmCaseAudit.VersionId = crmCaseVersionId;

        _context.CRMCaseAudits.Add(crmCaseAudit);

        return await _context.SaveChangesAsync() > 0;
    }
    public async Task<SpResponse> DeleteCaseAsync(CRMCase crmCase)
    {
        var result = await _caseRepository.UpdateEntityAsync(crmCase);
        return result.GetSpDeleteResponse<CRMCase>();
    }

    public async Task<CRMCase?> GetCaseAsync(Guid caseId) 
    => await _caseRepository.GetOneAsync(
                    filter => filter.IsActive && filter.Id == caseId);


    public async Task<CRMCase?> GetCaseByIdAsync(Guid caseId)
        => await _caseRepository.GetByKeyAsync(
                        filter => filter.Id == caseId,
                        includeFunc: query => query.Include(e => e.CRMCaseProblemType)
                                                .Include(e => e.CRMCasePriority)
                                                .Include(e => e.CRMCaseCategory)
                                                .Include(e => e.CRMCaseRequestType)
                                                .Include(e => e.CRMCaseType)
                                                .Include(e => e.CRMCaseResolutionType)
                                                .Include(e => e.CRMCaseServiceType)
                                                .Include(e => e.CRMCaseProblemReason)
                                                .Include(e => e.CRMCaseStatus)
                                                .Include(e => e.Company)
                                                .Include(e => e.CompanyAddress)
                                                .Include(e => e.CompanyContactPerson)
                                                .Include(e => e.CRMCaseStatusChanges).ThenInclude(navigationPropertyPath: assignedBy => assignedBy.ActionedByPerson)
                                                .Include(e => e.CRMCaseAssignedToTeam).ThenInclude(navigationPropertyPath: assigned => assigned.CRMTeam)
                                                .Include(e => e.CRMCaseAssignedToUser).ThenInclude(navigationPropertyPath: assigned => assigned.Person));

    //public async Task<PageData<Company>> GetAllCompanies(PaginationModel pagination, GetCompaniesFilter filter, CancellationToken token = default)
    public async Task<PageData<CRMCase>> GetCasesByFilterAsync(PaginationModel pagination, Filters.GetCRMCasesFilter filter, CancellationToken token = default)
    {
        List<Guid> listOfPersonIds = new List<Guid>();
        List<Guid> listOfAssignedByMeCasesIds = new List<Guid>();
        if (filter != null)
        {
            if (!string.IsNullOrEmpty(filter.AssignedToUserFirstName))
            {
                var people = await _personRepository.GetAsync(c => c.FirstName.Contains(filter.AssignedToUserFirstName));
                if (people != null)
                {
                    listOfPersonIds.AddRange(people.Select(p => p.Id).ToList());
                }
            }

            if (!string.IsNullOrEmpty(filter.AssignedToUserSurname))
            {
                var people = await _personRepository.GetAsync(c => c.Surname.Contains(filter.AssignedToUserSurname));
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

            if (!string.IsNullOrEmpty(filter.AssignedToUserEmployeeNumber))
            {
                var people = await _personRepository.GetAsync(c => c.EmployeeNumber.Contains(filter.AssignedToUserEmployeeNumber));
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

            if (!string.IsNullOrEmpty(filter.AssignedToUserIDNumber))
            {
                var people = await _personRepository.GetAsync(c => c.IDNumber.Contains(filter.AssignedToUserIDNumber));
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

            if (!string.IsNullOrEmpty(filter.AssignedToUserPassportNumber))
            {
                var people = await _personRepository.GetAsync(c => c.PassportNumber.Contains(filter.AssignedToUserPassportNumber));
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

            if (filter.AssignedByMeToFA.HasValue && filter.AssignedByMeToFA.Value != Guid.Empty)
            {

                var crmCaseStatusChanges = await _caseStatusChangeRepository.GetAsync(c=> c.CreatedBy == filter.AssignedByMeToFA.Value && (c.CRMCaseStatus.Code == "NW" || c.CRMCaseStatus.Code == "ASS" || c.CRMCaseStatus.Code == "REAS"));
                
                if (crmCaseStatusChanges != null)
                {
                    foreach (var caseId in crmCaseStatusChanges.Select(p => p.CRMCaseId).ToList())
                    {
                        if (!listOfAssignedByMeCasesIds.Contains(caseId))
                        {
                            listOfAssignedByMeCasesIds.Add(caseId);
                        }
                    }
                }
            }
        }

        Expression<Func<CRMCase, bool>> query_filter = BuildFilterParams(filter, listOfPersonIds, listOfAssignedByMeCasesIds);
        return await _caseRepository.GetPagedAsync(
                            pagination, query_filter,
                            query => query.ExtendCRMCaseIncludes(),
                           ((pagination.SortBy != string.Empty) ? pagination.SortBy : "Created|desc"), token);
    }

    public async Task<PageData<CRMCaseDocument>> GetAllCRMCaseDocuments(PaginationModel pagination, GetCRMDocumentFilter filter, CancellationToken token = default)
    {
        Expression<Func<CRMCaseDocument, bool>> query_filter = BuildDocumentFilterParams(filter);
        return await _caseDocumentRepository.GetPagedAsync(
                                pagination, query_filter,
                                query => query.Include(x => x.CRMCase).ThenInclude(x => x.CRMCaseDocuments),
                                pagination.SortBy, token);
    }
    private static Expression<Func<CRMCase, bool>> BuildFilterParams(Filters.GetCRMCasesFilter filter, List<Guid> listOfPersonIds, List<Guid> listOfAssignedByMeCasesIds)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        Expression<Func<CRMCase, bool>> predicate = e => true;

        if (filter.CompanyId.HasValue && filter.CompanyId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.Id == filter.CompanyId.Value);
        }
        if (filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }
        if (!string.IsNullOrEmpty(filter.ReferenceNo))
        {
            predicate = predicate.And(e => e.ReferenceNo.Contains(filter.ReferenceNo));
        }
        if (!string.IsNullOrEmpty(filter.CustReferenceNo))
        {
            predicate = predicate.And(e => e.CustReferenceNo.Contains(filter.CustReferenceNo));
        }
        if (!string.IsNullOrEmpty(filter.Description))
        {
            predicate = predicate.And(e => e.Description.Contains(filter.Description));
        }
        if (!string.IsNullOrEmpty(filter.ProblemDetail))
        {
            predicate = predicate.And(e => e.ProblemDetail.Contains(filter.ProblemDetail));
        }
        if (!string.IsNullOrEmpty(filter.TradingAs))
        {
            predicate = predicate.And(e => e.Company != null && e.Company.TradingAs.Contains(filter.TradingAs));
        }
        if (!string.IsNullOrEmpty(filter.CompanyName))
        {
            predicate = predicate.And(e => e.Company != null && e.Company.CompanyName.Contains(filter.CompanyName));
        }
        if (!string.IsNullOrEmpty(filter.RetailerId))
        {
            predicate = predicate.And(e => e.Company != null && e.Company.RetailerProfile.RetailerId.Contains(filter.RetailerId));
        }
        if (filter.CRMCaseStatusId.HasValue)
        {
            predicate = predicate.And(e => e.CRMCaseStatusId == filter.CRMCaseStatusId.Value);
        }
        if (filter.CRMCaseTypeId.HasValue)
        {
            predicate = predicate.And(e => e.CRMCaseTypeId == filter.CRMCaseTypeId.Value);
        }
        if (filter.CRMCaseServiceTypeId.HasValue)
        {
            predicate = predicate.And(e => e.CRMCaseServiceTypeId == filter.CRMCaseServiceTypeId.Value);
        }
        if (filter.CRMCaseRequestTypeId.HasValue)
        {
            predicate = predicate.And(e => e.CRMCaseRequestTypeId == filter.CRMCaseRequestTypeId.Value);
        }
        if (filter.CRMCaseCategoryId.HasValue)
        {
            predicate = predicate.And(e => e.CRMCaseCategoryId == filter.CRMCaseCategoryId.Value);
        }
        if (filter.CRMCaseProblemTypeId.HasValue)
        {
            predicate = predicate.And(e => e.CRMCaseProblemTypeId == filter.CRMCaseProblemTypeId.Value);
        }
        if (filter.CRMCaseProblemReasonId.HasValue)
        {
            predicate = predicate.And(e => e.CRMCaseProblemReasonId == filter.CRMCaseProblemReasonId.Value);
        }
        if (filter.CRMCaseResolutionTypeId.HasValue)
        {
            predicate = predicate.And(e => e.CRMCaseResolutionTypeId == filter.CRMCaseResolutionTypeId.Value);
        }

        if (!string.IsNullOrEmpty(filter.AssignedToUserFirstName) || !string.IsNullOrEmpty(filter.AssignedToUserSurname) || !string.IsNullOrEmpty(filter.AssignedToUserEmployeeNumber)
            || !string.IsNullOrEmpty(filter.AssignedToUserIDNumber) || !string.IsNullOrEmpty(filter.AssignedToUserPassportNumber))
        {
            if (listOfPersonIds != null && listOfPersonIds.Count > 0)
            {
                predicate = predicate.And(e => listOfPersonIds.Contains(e.CRMCaseAssignedToUser.PersonId));
            }
            else
            {
                predicate = predicate.And(e => e.Id == Guid.Empty);
            }
        }

        if (filter.AssignedToTeamId.HasValue && filter.AssignedToTeamId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.CRMCaseAssignedToTeam.CRMTeamId == filter.AssignedToTeamId.Value);
        }

        if (filter.AssignedByMeToFA.HasValue && filter.AssignedByMeToFA.Value != Guid.Empty)
        {
            if (listOfAssignedByMeCasesIds != null && listOfAssignedByMeCasesIds.Count > 0)
            {
                predicate = predicate.And(e => listOfAssignedByMeCasesIds.Contains(e.Id));
            }
            else
            {
                predicate = predicate.And(e => e.Id == Guid.Empty);
            }
        }

        if (filter.AssignedToFA.HasValue && filter.AssignedToFA.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.CRMCaseAssignedToUser.PersonId == filter.AssignedToFA.Value);
        }

        if (filter.IsCallCenterCRMCase.HasValue)
        {
            predicate = predicate.And(e => e.IsCallCenterCRMCase == filter.IsCallCenterCRMCase.Value);
        }

        if (filter.RegionId.HasValue && filter.RegionId.Value != Guid.Empty)
        {
            if (filter.IsCallCenterCRMCase.HasValue)
            {
                if (filter.IsCallCenterCRMCase.Value)
                {
                    predicate = predicate.And(e => e.RegionId == filter.RegionId.Value && e.IsCallCenterCRMCase == true);
                }
                else
                {
                    predicate = predicate.And(e => e.RegionId == filter.RegionId.Value && e.IsCallCenterCRMCase == false);
                }
            }
            else
            {
                predicate = predicate.And(e => e.RegionId == filter.RegionId.Value && e.IsCallCenterCRMCase == false);
                predicate = predicate.Or(e => (e.IsCallCenterCRMCase == true && e.CRMCaseStatus.Code != "NW" && e.CRMCaseStatus.Code != "RES" && e.RegionId == filter.RegionId.Value));
            }
        }

        if (filter.IsResolved.HasValue)
        {
            predicate = predicate.And(e => e.IsResolved == filter.IsResolved.Value);
        }


        if (filter.Open.HasValue)
        {
            if (filter.Open.Value)
            {

                if (filter.IsCallCenterCRMCase.HasValue)
                {
                    if (filter.IsCallCenterCRMCase.Value)
                    {
                        predicate = predicate.And(e => e.CRMCaseStatus.Code == "NW");
                    }
                    else
                    {
                        predicate = predicate.And(e => (e.CRMCaseStatus.Code != "CLSD" && e.CRMCaseStatus.Code != "RES" && e.CRMCaseStatus.Code != "CAN") || e.CRMCaseStatus.Code == "NW");
                    }
                }
                else
                {
                    predicate = predicate.And(e => (e.CRMCaseStatus.Code != "CLSD" && e.CRMCaseStatus.Code != "RES" && e.CRMCaseStatus.Code != "CAN") || e.CRMCaseStatus.Code == "NW");
                }

            }
        }

        if (filter.New.HasValue)
        {
            if (filter.New.Value)
            {

                if (filter.IsCallCenterCRMCase.HasValue)
                {
                    if (filter.IsCallCenterCRMCase.Value)
                    {
                        predicate = predicate.And(e => e.IsCallCenterCRMCase == true && e.CRMCaseStatus.Code == "NW");
                    }
                    else
                    {
                        predicate = predicate.And(e => e.IsCallCenterCRMCase == false && e.CRMCaseStatus.Code == "NW");
                    }
                }
                else
                {
                    predicate = predicate.And(e => e.IsCallCenterCRMCase == false && e.CRMCaseStatus.Code == "NW");
                }

            }
        }

        if (filter.Closed.HasValue)
        {
            if (filter.Closed.Value)
            {
                predicate = predicate.And(e => e.CRMCaseStatus.Code == "CLSD");
            }
        }

        if (filter.Resolved.HasValue)
        {
            if (filter.Resolved.Value)
            {
                predicate = predicate.And(e => e.CRMCaseStatus.Code == "RES");
            }
        }

        if (filter.Updated.HasValue)
        {
            if (filter.Updated.Value)
            {
                predicate = predicate.And(e => e.CRMCaseStatus.Code != "CLSD" && e.CRMCaseStatus.Code != "RES" && e.CRMCaseStatus.Code != "NW" && e.CRMCaseStatus.Code != "CAN");
            }
        }

        if (filter.Assigned.HasValue)
        {
            if (filter.Assigned.Value)
            {
                predicate = predicate.And(e => e.CRMCaseStatus.Code == "ASS" || e.CRMCaseStatus.Code == "REAS");
            }
        }

        if (filter.Overdue.HasValue)
        {
            if (filter.Overdue.Value)
            {
                predicate = predicate.And(e => ((e.IsCallCenterCRMCase == false && e.CRMCaseStatus.Code != "CLSD" && e.CRMCaseStatus.Code != "RES" && e.CRMCaseStatus.Code != "CAN") || (e.IsCallCenterCRMCase == true && (e.CRMCaseStatus.Code == "ASS" || e.CRMCaseStatus.Code == "REAS"))) && (e.Created.AddHours(72) < DateTimeOffset.Now));
            }
        }

        if (!string.IsNullOrEmpty(filter.ReportedByFullName))
        {
            predicate = predicate.And(e => e.ReportedByFullName.Contains(filter.ReportedByFullName));
        }

        if (!string.IsNullOrEmpty(filter.ReportedByContactNumber))
        {
            predicate = predicate.And(e => e.ReportedByContactNumber.Contains(filter.ReportedByContactNumber));
        }

        if (filter.ChannelId.HasValue)
        {
            predicate = predicate.And(e => e.CRMCaseChannelId == filter.ChannelId.Value);
        }

        if (!string.IsNullOrEmpty(filter.ShortDescription))
        {
            predicate = predicate.And(e => e.CRMCaseRequestType.Description.Contains(filter.ShortDescription));
        }

        if (!string.IsNullOrEmpty(filter.RootCause))
        {
            predicate = predicate.And(e => e.CRMCaseCategory.Description.Contains(filter.RootCause));
        }

        if (filter.RootCauseId.HasValue)
        {
            predicate = predicate.And(e => e.CRMCaseCategoryId == filter.RootCauseId.Value);
        }

        if (filter.ShortDescriptionId.HasValue)
        {
            predicate = predicate.And(e => e.CRMCaseRequestTypeId == filter.ShortDescriptionId.Value);
        }

        return predicate;
    }

    private static Expression<Func<CRMCaseDocument, bool>> BuildDocumentFilterParams(GetCRMDocumentFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        Expression<Func<CRMCaseDocument, bool>> predicate = e => true;

        if (filter.CaseId.HasValue && filter.CaseId.Value != null && filter.CaseId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.CRMCaseId == filter.CaseId);
        }

        if (filter.DocumentId.HasValue && filter.DocumentId.Value != null && filter.DocumentId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.DocumentId == filter.DocumentId.Value);
        }

        if (filter.ReferenceNo.HasValue && filter.ReferenceNo.Value != null && filter.ReferenceNo.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.ReferenceNo == filter.ReferenceNo);
        }     

        return predicate;
    }

    public async Task<PageData<CRMCase>> GetCasesForExportByFilterAsync(CaseCsvExportInputModel filters)   
    {
        Expression<Func<CRMCase, bool>> filter = p => (!p.IsDeleted);

        if (filters.CaseTypeIds.IsNotNullOrEmpty())
        {
            var caseTypeIdsArray = filters.CaseTypeIds.Split(',').Select(int.Parse);
            filter = filter.And(p => caseTypeIdsArray.Contains(p.CRMCaseTypeId.Value));
        }
        if (filters.CaseStatusIds.IsNotNullOrEmpty())
        {
            var caseStatusIdsArray = filters.CaseStatusIds.Split(',').Select(int.Parse);
            filter = filter.And(p => caseStatusIdsArray.Contains(p.CRMCaseStatusId.Value));
        }
        if (filters.IsActive.IsNotNull())
        {
            filter = filter.And(p => p.IsActive == filters.IsActive);
        }

        // Include related entities in the query
        return await _caseRepository.GetPagedAsync(
                            pagination: new BuildingBlocks.Domain.Models.PaginationModel { Page = filters.PageNumber, PageSize = filters.PageSize },
                            filter: filter,
                            includeFunc: query => query.Include(e => e.CRMCaseProblemType)
                                                    .Include(e => e.CRMCasePriority)
                                                    .Include(e => e.CRMCaseCategory)
                                                    .Include(e => e.CRMCaseRequestType)
                                                    .Include(e => e.CRMCaseType)
                                                    .Include(e => e.CRMCaseResolutionType)
                                                    .Include(e => e.CRMCaseServiceType)
                                                    .Include(e => e.CRMCaseProblemReason)
                                                    .Include(e => e.CRMCaseStatus)
                                                    .Include(e => e.Company),
                            orderBy: "Created");
    }

    public async Task<SpResponse> AddCaseAssignedToTeamAsync(CRMCaseAssignedToTeam assignedToTeam, CRMCase crmCase)
    {
        var result = await _caseAssignedToTeamRepository.CreateAsync(assignedToTeam);
        return result.GetSpStatusSetResponse<CRMCase>(crmCase.CRMCaseStatusId.Value.ToEnumString<CrmCaseStatusEnum>());
    }
    public async Task<SpResponse> UpdateCaseAssignedToTeamAsync(CRMCaseAssignedToTeam assignedToTeam, CRMCase crmCase)
    {
        assignedToTeam.Created = DateTime.UtcNow;
        var result = await _caseAssignedToTeamRepository.UpdateEntityAsync(assignedToTeam);
        return result.GetSpStatusSetResponse<CRMCase>(crmCase.CRMCaseStatusId.Value.ToEnumString<CrmCaseStatusEnum>());
    }

    public async Task<CRMCaseAssignedToTeam?> GetCaseAssignedToTeamAsync(Guid caseId) 
    {
        var data = await _caseAssignedToTeamRepository.GetSingleAsync(x => (x.CRMCaseId == caseId), true);
        return data;
    }

    public async Task<SpResponse> AddCaseAssignedToUserAsync(CRMCaseAssignedToUser assignedToUser, CRMCase crmCase)
    {
        assignedToUser.Created = DateTime.UtcNow;
        var result = await _caseAssignedToUserRepository.CreateAsync(assignedToUser);
        return result.GetSpStatusSetResponse<CRMCase>(crmCase.CRMCaseStatusId.Value.ToEnumString<CrmCaseStatusEnum>());
    }
    public async Task<SpResponse> UpdateCaseAssignedToUserAsync(CRMCaseAssignedToUser assignedToUser, CRMCase crmCase)
    {
        assignedToUser.Created = DateTime.UtcNow;
        var result = await _caseAssignedToUserRepository.UpdateEntityAsync(assignedToUser);
        return result.GetSpStatusSetResponse<CRMCase>(crmCase.CRMCaseStatusId.Value.ToEnumString<CrmCaseStatusEnum>());
    }

    public async Task<SpResponse> AddCaseStatusChangeAsync(CRMCaseStatusChange statusChange) 
    {
        await _context.CRMCaseStatusChanges.AddAsync(statusChange);
        var result = await _context.SaveChangesAsync();
        return result.GetSpCreateResponse<CRMCaseStatusChange>();
    }

    public async Task<CRMCaseAssignedToUser?> GetCaseAssignedToUserAsync(Guid caseId)
    {
        var data = await _caseAssignedToUserRepository.GetSingleAsync(x => (x.CRMCaseId == caseId), true);
        return data;
    }

    public async Task<PageData<CRMCaseDocument>> GetAllCrmCaseDocuments(PaginationModel pagination, GetCRMDocumentFilter filter, CancellationToken token = default)
    {
        Expression<Func<CRMCaseDocument, bool>> query_filter = BuildDocumentFilterParams(filter);
        return await _caseDocumentRepository.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendCRMCaseDocumentIncludes(),
                                pagination.SortBy, token);
    }

    public async Task<SpResponse> RemoveAssignedUserFromCaseAsync(CRMCaseAssignedToUser assignedToUser, CRMCase crmCase)
    {
        _context.CRMCaseAssignedToUsers.Remove(assignedToUser);
        var result = await _context.SaveChangesAsync();
        return result.GetSpStatusSetResponse<CRMCase>(crmCase.CRMCaseStatusId.Value.ToEnumString<CrmCaseStatusEnum>());
    }

    public async Task<CreateSalesLeadOutput> CreateSalesLead(CreateSalesLeadInput request)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));


        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                var createResult = new CreateSalesLeadOutput();

                var model = request.salesLead.Adapt<Company>();

                if (model == null)
                    throw new ArgumentNullException(nameof(model));

                model.Id = Guid.NewGuid();

                model.CompanyStatusId = (int)CompanyStatusEnum.New;
                model.IsActive = false;

                await _context.Companies.AddAsync(model);

                // Add Initial Company Audit or History Record
                var companyAudit = model.Adapt<CompanyAudit>();
                companyAudit.HistoryId = Guid.NewGuid();
                companyAudit.VersionId = 1;
                _context.CompanyAudits.Add(companyAudit);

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


                createResult.salesLead = model.Adapt<CompanyDto>();
                //Create Company Address

                var companyAddress = request.leadAddress.Adapt<Address>();
                companyAddress.PostalCode = string.Empty;
                companyAddress.CompanyId = model.Id;
                await _context.Addresses.AddAsync(companyAddress);

                // Add Initial Address Audit or History Record
                var addressAudit = companyAddress.Adapt<AddressAudit>();
                addressAudit.HistoryId = Guid.NewGuid();
                addressAudit.VersionId = 1;
                _context.AddressAudits.Add(addressAudit);

                await _context.SaveChangesAsync();

                createResult.leadAddress = companyAddress;

                //Create Person Contact
                var person = request.personContact.Adapt<Person>();
                if (person.mig_pers_id == null || !person.mig_pers_id.HasValue || person.mig_pers_id <= 0)
                {
                    int? migId = _context.People.Max(x => x.mig_pers_id);

                    if (migId.HasValue)
                        person.mig_pers_id = migId.Value + 1;
                }

                if (person == null)
                    throw new ArgumentNullException(nameof(person));

                person.Id = Guid.NewGuid();
                person.IsActive = true;
                person.Created = DateTimeOffset.Now;
                person.Modified = DateTimeOffset.Now;
                person.TitleId = 1;
                person.GenderId = 1;

                person.Companies.Add(model);

                await _context.AddAsync(person);

                // Add Initial Person Audit or History Record
                var personAudit = person.Adapt<PersonAudit>();
                personAudit.HistoryId = Guid.NewGuid();
                personAudit.VersionId = 1;
                _context.PersonAudits.Add(personAudit);

                await _context.SaveChangesAsync();

                createResult.personContact = person.Adapt<PersonDto>();

                //Create Contact Detail
                var contactDetails = request.contactDetails.Adapt<List<ContactDetail>>();
                if (contactDetails == null)
                    throw new ArgumentNullException(nameof(contactDetails));

                foreach (var contactDetail in contactDetails)
                {
                    contactDetail.Id = Guid.NewGuid();
                    contactDetail.IsActive = true;
                    contactDetail.Created = DateTimeOffset.Now;
                    contactDetail.Modified = DateTimeOffset.Now;
                    contactDetail.PersonId = person.Id;
                    contactDetail.CompanyId = model.Id;


                    await _context.ContactDetails.AddAsync(contactDetail);

                    // Add Initial Contact Detail Audit or History Record
                    var contactDetailAudit = contactDetail.Adapt<ContactDetailAudit>();
                    contactDetailAudit.HistoryId = Guid.NewGuid();
                    contactDetailAudit.VersionId = 1;
                    _context.ContactDetailAudits.Add(contactDetailAudit);


                    await _context.SaveChangesAsync();
                }

                createResult.contactDetails = contactDetails.Adapt<List<ContactDetailDto>>();

                //CRMCase

                var loggedInUser = await _context.People.Include(c => c.CRMTeams).Where(c => c.ids_usr_sub == model.CreatedBy).FirstOrDefaultAsync();

                var jobCardType = await _context.JobCardTypes.Where(c => c.Code == "SV").FirstOrDefaultAsync();

                var caseRequestType = await _context.CRMCaseRequestTypes.Where(c => c.Code == "SV").FirstOrDefaultAsync();

                var crmCase = request.crmCase.Adapt<CRMCase>();

                if (crmCase == null)
                    throw new ArgumentNullException(nameof(crmCase));

                crmCase.Id = Guid.NewGuid();

                var crmTeamLoggedInUser = loggedInUser.CRMTeams.FirstOrDefault();

                //Add the team to the case
                if (crmTeamLoggedInUser != null)
                {
                    crmCase.CRMCaseAssignedToTeam = new CRMCaseAssignedToTeam() { CRMCaseId = crmCase.Id, CRMTeamId = crmTeamLoggedInUser.Id };
                }
               
                crmCase.CRMCaseAssignedToUser = new CRMCaseAssignedToUser() { CRMCaseId = crmCase.Id, PersonId = loggedInUser.Id };
                
                crmCase.CRMCaseStatusChanges.Add(new CRMCaseStatusChange() { CRMCaseId = crmCase.Id, IsActive = true, CRMCaseStatusId = 1, IsDeleted = false, Created = DateTimeOffset.Now, CreatedBy = model.CreatedBy });


                crmCase.IsActive = true;
                crmCase.Created = DateTimeOffset.Now;
                crmCase.Modified = DateTimeOffset.Now;
                crmCase.CRMCaseRequestTypeId = caseRequestType?.Id;
                crmCase.CompanyId = model.Id;
                crmCase.CompanyAddressId = companyAddress.Id;
                crmCase.CompanyContactPersonId = person.Id;

                if (crmCase.CRMCaseAssignedToTeam != null)
                    crmCase.CRMCaseAssignedToTeam.Created = DateTimeOffset.Now;

                await _context.CRMCases.AddAsync(crmCase);

                //Add Initial Audit Record
                //*****************************
                var crmCaseAudit = crmCase.Adapt<CRMCaseAudit>();
                crmCaseAudit.HistoryId = Guid.NewGuid();
                crmCaseAudit.VersionId = 1;
                _context.CRMCaseAudits.Add(crmCaseAudit);

                await _context.SaveChangesAsync();

                createResult.crmCase = crmCase;

                if (crmCase.CRMCaseAssignedToTeam != null)
                {
                    var assignedteam = await _crmTeamRepository.GetByKeyAsync(c => c.Id == crmCase.CRMCaseAssignedToTeam.CRMTeamId);
                    if (assignedteam != null)
                    {
                        if (assignedteam.Email != null)
                        {
                            if (_appSettingsConfig.SendNotification == true)
                            {
                                var result = await _emailService.SendEmail(new Email.Data.SingleEmailModel()
                                {
                                    ToRecipient = assignedteam.Email,
                                    Subject = "Case Assigned To Team" //,
                                                                      //Body = "<b>OMS CRM Case:</b>" + "</br> " + "Case Reference No: " + crmCase.ReferenceNo + "</br> " + "Description: " + crmCase.Description + "</br> " + "Problem Detail: " + crmCase.ProblemDetail + "</br> " + "Date Created: " + crmCase.Created.ToString()
                                                                      //+ "</br> " + "Assigned Team: " + assignedteam.Description + "</br> "

                                }, new Email.Data.EmailDataModel()
                                {
                                    CaseReferenceNo = crmCase.ReferenceNo,
                                    CaseId = crmCase.Id.ToString(),
                                    Description = crmCase.Description,
                                    ProblemDetail = crmCase.ProblemDetail,
                                    DateLogged = crmCase.Created.ToString(),
                                    AssignedTeam = assignedteam.Description,
                                    TemplateName = "CRMCaseAssignedToTeam",
                                    WebsiteLink = _appSettingsConfig.WebsiteUrl,
                                    CaseLink = _appSettingsConfig.WebsiteUrl + "/crm-cases/" + crmCase.Id.ToString() + "/details",
                                    TemplatePath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.EmailNotificationTemplatesPath,
                                    LogoPath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.ImagesPath
                                });
                            }
                        }
                    }
                }

                if (crmCase.CRMCaseAssignedToUser != null)
                {
                    if (crmCase.CRMCaseAssignedToUser.PersonId != null)
                    {
                        var assignedPerson = await _personRepository.GetByKeyAsync(c => c.Id == crmCase.CRMCaseAssignedToUser.PersonId);
                        if (assignedPerson != null)
                        {
                            if (assignedPerson.EmailAddress != null)
                            {
                                if (_appSettingsConfig.SendNotification == true)
                                {
                                    var mailResult = await _emailService.SendEmail(new Email.Data.SingleEmailModel()
                                    {
                                        ToRecipient = assignedPerson.EmailAddress,
                                        Subject = "CRM Case Assigned To FA",

                                    }, new Email.Data.EmailDataModel()
                                    {
                                        ReferenceNo = crmCase.ReferenceNo,
                                        CaseReferenceNo = crmCase.ReferenceNo,
                                        CaseId = crmCase.Id.ToString(),
                                        Description = crmCase.Description,
                                        ProblemDetail = crmCase.ProblemDetail,
                                        DateLogged = crmCase.Created.ToString(),
                                        AssignedToFA = assignedPerson.FirstName + " " + assignedPerson.Surname,
                                        TemplateName = "CRMCaseAssignedToFA",
                                        WebsiteLink = _appSettingsConfig.WebsiteUrl,
                                        CaseLink = _appSettingsConfig.WebsiteUrl + "/crm-cases/" + crmCase.Id.ToString() + "/details",
                                        TemplatePath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.EmailNotificationTemplatesPath,
                                        LogoPath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.ImagesPath
                                    });
                                }
                            }
                        }
                    }
                }

                ///********
                var jobCard = request.jobCard.Adapt<JobCard>();

                

                jobCard.Id = Guid.NewGuid();
                jobCard.IsActive = true;
                jobCard.CurrentStatusId = (jobCard.AssignedToId != null) ? (int)JobCardStatusEnum.Completed : (int)JobCardStatusEnum.Assigned;
                jobCard.Created = DateTimeOffset.Now;
                jobCard.Modified = DateTimeOffset.Now;
                jobCard.JobCardTypeId = (jobCardType != null) ? jobCardType.Id : 6;
                jobCard.AssignedToId = loggedInUser.Id;
                jobCard.CRMCaseId = crmCase.Id;

                var address = companyAddress;
                if (crmCase != null)
                {
                    var jobCardCaseDetail = new JobCardCaseDetail
                    {
                        JobCardId = jobCard.Id,
                        RetailerId = model.Id.ToString(),
                        ReferenceNo = crmCase.ReferenceNo,
                        CustReferenceNo = crmCase.CustReferenceNo,
                        RouteNumber = string.Empty,
                        Description = crmCase.Description,
                        ProblemDetail = crmCase.ProblemDetail,
                        SalesRegionName = string.Empty,
                        TeamName = (crmCase.CRMCaseAssignedToTeam != null) ? crmCase.CRMCaseAssignedToTeam?.CRMTeam.Description : string.Empty,
                        ProblemShortDescription = (crmCase.CRMCaseProblemType != null) ? crmCase.CRMCaseProblemType.Code : string.Empty,
                        ProblemTypeId = crmCase.CRMCaseProblemTypeId,
                        ProblemDescription = (crmCase.CRMCaseProblemType != null) ? crmCase.CRMCaseProblemType.Description : string.Empty,
                        CompanyName = (crmCase.Company != null) ? crmCase.Company.CompanyName : string.Empty,
                        ContactName = person.FirstName + ' ' + person.Surname,
                        ContactNumber = (createResult.contactDetails != null) ? ((createResult.contactDetails.Count > 0) ? ((createResult.contactDetails.FirstOrDefault(c => c.IsPrimary)?.ContactValue != null) ? createResult.contactDetails.FirstOrDefault(c => c.IsPrimary).ContactValue : createResult.contactDetails.FirstOrDefault().ContactValue) : string.Empty) : string.Empty,
                        AddressRegionId = (address != null) ? address.RegionId : Guid.Empty,
                        AddressLine1 = (address != null) ? address.Line1 : string.Empty,
                        AddressLine2 = (address != null) ? address.Line2 : string.Empty,
                        AddressLine3 =  string.Empty,
                        AddressLine4 = string.Empty,
                        AddressPostalCode = (address != null) ? address.PostalCode : string.Empty,
                        AddressCity = (address != null) ? address.City : string.Empty,
                        GPSCoOrdinates = (address != null) ? address.GPSCoOrdinates : string.Empty
                    };

                    jobCard.JobCardCaseDetail = jobCardCaseDetail;
                }

                //catering for multiple status changes
                if (request.jobCard.JobCardStatusChanges != null)
                {
                    int count = 0;
                    foreach (var statusChange in request.jobCard.JobCardStatusChanges)
                    {
                        count++;
                        var newstatusChange = new JobCardStatusChange
                        {
                            IsActive = true,
                            JobCardId = jobCard.Id,
                            JobCardStatusId = statusChange.JobCardStatusId,
                            ODOReading = statusChange.ODOReading,
                            GPSCoOrdinates = statusChange.GPSCoOrdinates,
                            AssignedToId = loggedInUser.Id,
                            SortId = count,
                            Created = jobCard.Created,
                            CreatedBy = jobCard.CreatedBy,
                            Modified = jobCard.Modified,
                            ModifiedBy = jobCard.ModifiedBy,
                        };

                        jobCard.JobCardStatusChanges.Add(newstatusChange);
                    }
                }

                var resultv = await _context.JobCards.AddAsync(jobCard);

                    //Add Initial Audit Record

                    var jobCardAudit = jobCard.Adapt<JobCardAudit>();
                    jobCardAudit.CurrentStatus = null;
                    jobCardAudit.AssignedTo = null;
                    jobCardAudit.AssignedToId = loggedInUser.Id;
                    jobCardAudit.HistoryId = Guid.NewGuid();
                    jobCardAudit.VersionId = 1;
                    _context.JobCardAudits.Add(jobCardAudit);

                await _context.SaveChangesAsync();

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
                
                createResult.jobCard = jobCard;

                if (model.ContextId != null)
                {
                    if (model.ContextId == ((int)CompanyContextIdFilter.Lead))
                    {
                        var countOfSavedEntities = await _context.SaveChangesAsync();
                        await trans.CommitAsync();
                        return createResult;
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

    public async Task<CrmCaseStatusCountResponse> GetCrmCaseStatusCountResponseByRegionIdAsync(Guid RegionId)
    {
        var closed = await _context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "CLSD" && c.CRMCaseStatus.Code == "RES") && c.RegionId == RegionId && c.IsCallCenterCRMCase == true).CountAsync();
        var opened = await _context.CRMCases.Where(c => (c.CRMCaseStatus.Code != "CLSD" && c.CRMCaseStatus.Code != "RES") && c.RegionId == RegionId && c.IsCallCenterCRMCase == true).CountAsync();

        var updated = await _context.CRMCases.Where(c => (c.Modified.Value.Year == DateTimeOffset.Now.Year &&
        c.Modified.Value.Month == DateTimeOffset.Now.Month && c.Modified.Value.Day == DateTimeOffset.Now.Day) && c.RegionId == RegionId && c.IsCallCenterCRMCase == true).CountAsync();

        return new CrmCaseStatusCountResponse() { ClosedCount = closed, OpenCount = opened, UpdatedCount = updated };
    }

    public async Task<List<CrmCaseStatusCountResponse>> GetCrmCaseStatusCountResponsePerRegionAsync()
    {

        var result = await (from reg in _context.Regions.Where(c=> c.IsPrimary && c.IsActive)
        orderby reg.SortId
                       select new CrmCaseStatusCountResponse { Region = reg, ClosedCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "CLSD" || c.CRMCaseStatus.Code == "RES") && c.RegionId == reg.Id && c.IsCallCenterCRMCase == true).Count()),
                           OpenCount = (_context.CRMCases.Where(c => c.CRMCaseStatus.Code == "NW" && c.RegionId == reg.Id && c.IsCallCenterCRMCase == true).Count()),
                           UpdatedCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code != "CLSD" && c.CRMCaseStatus.Code != "RES" && c.CRMCaseStatus.Code != "NW" && c.CRMCaseStatus.Code != "CAN") && c.RegionId == reg.Id && c.IsCallCenterCRMCase == true).Count())
                       }).ToListAsync();
        return result;
    }

    public async Task<TotalCrmCaseStatusCountResponse> GetV2CrmCaseStatusCountResponsePerRegionAsync()
    {
        var TotalResult = new TotalCrmCaseStatusCountResponse()
        {
            ResolvedCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "RES") && c.IsCallCenterCRMCase == true).Count()),
            ClosedCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "CLSD") && c.IsCallCenterCRMCase == true).Count()),
            NewCount = (_context.CRMCases.Where(c => c.CRMCaseStatus.Code == "NW" && c.IsCallCenterCRMCase == true).Count()),
            AssignedCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "ASS" || c.CRMCaseStatus.Code == "REAS") && c.IsCallCenterCRMCase == true).Count())
        };

        var result = await (from reg in _context.Regions.Where(c => c.IsPrimary && c.IsActive)
                            orderby reg.SortId
                            select new CrmCaseStatusCountResponse
                            {
                                Region = reg,
                                ResolvedCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "RES") && c.RegionId == reg.Id && c.IsCallCenterCRMCase == true).Count()),
                                ClosedCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "CLSD") && c.RegionId == reg.Id && c.IsCallCenterCRMCase == true).Count()),
                                NewCount = (_context.CRMCases.Where(c => c.CRMCaseStatus.Code == "NW" && c.RegionId == reg.Id && c.IsCallCenterCRMCase == true).Count()),
                                AssignedCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "ASS" || c.CRMCaseStatus.Code == "REAS") && c.RegionId == reg.Id && c.IsCallCenterCRMCase == true).Count())
                            }).ToListAsync();

        TotalResult.CrmCaseStatusCountResponses = result;
        return TotalResult;
    }
    public async Task<List<CrmCaseStatusCountResponse>> GetInternalCrmCaseStatusCountResponsePerOpenAssignedOverdueCategoryAsync()
    {
        var result = await (from reg in _context.Regions.Where(c => c.IsPrimary && c.IsActive)
                            orderby reg.SortId
                            select new CrmCaseStatusCountResponse
                            {
                                Region = reg,
                                AssignedCount = (_context.CRMCases.Where(c => ((c.CRMCaseStatus.Code != "CLSD" && c.CRMCaseStatus.Code != "RES" && c.CRMCaseStatus.Code != "CAN") && (c.CRMCaseStatus.Code == "ASS" || c.CRMCaseStatus.Code == "REAS")) && c.IsCallCenterCRMCase == false && c.RegionId == reg.Id && (c.CRMCaseAssignedToUser != null || c.CRMCaseAssignedToTeam != null)).Count()),
                                OpenCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code != "CLSD" && c.CRMCaseStatus.Code != "RES" && c.CRMCaseStatus.Code != "CAN") && c.RegionId == reg.Id).Count()),
                                NewCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "NW") && c.RegionId == reg.Id).Count()),
                                OverdueCount = _context.CRMCases.Where(c => (c.CRMCaseStatus.Code != "CLSD" && c.CRMCaseStatus.Code != "RES" && c.CRMCaseStatus.Code != "CAN") && c.RegionId == reg.Id && (c.Created.AddHours(72) < DateTimeOffset.Now)).Count(),
                                ClosedCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "CLSD" || c.CRMCaseStatus.Code == "RES") && c.RegionId == reg.Id).Count())
                            }).ToListAsync();

        return result;
    }

    public async Task<List<CrmCaseStatusCountResponse>> GetInternalV2CrmCaseStatusCountResponsePerOpenAssignedOverdueCategoryAsync()
    {
        var result = await (from reg in _context.Regions.Where(c => c.IsPrimary && c.IsActive)
                            orderby reg.SortId
                            select new CrmCaseStatusCountResponse
                            {
                                Region = reg,
                                AssignedCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "ASS" || c.CRMCaseStatus.Code == "REAS") && c.RegionId == reg.Id).Count()),
                                OpenCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code != "CLSD" && c.CRMCaseStatus.Code != "RES" && c.CRMCaseStatus.Code != "CAN") && c.RegionId == reg.Id).Count()),
                                NewCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "NW") && c.RegionId == reg.Id).Count()),
                                OverdueCount = _context.CRMCases.Where(c => (c.CRMCaseStatus.Code != "CLSD" && c.CRMCaseStatus.Code != "RES" && c.CRMCaseStatus.Code != "CAN") && c.RegionId == reg.Id && (c.Created.AddHours(72) < DateTimeOffset.Now)).Count(),
                                ClosedCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "CLSD" || c.CRMCaseStatus.Code == "RES") && c.RegionId == reg.Id).Count())
                            }).ToListAsync();

        return result;
    }

    public async Task<TotalCrmCaseStatusCountResponse> GetInternalV3CrmCaseStatusCountResponsePerOpenAssignedOverdueCategoryAsync()
    {
        var TotalResult = new TotalCrmCaseStatusCountResponse()
        {
           OpenCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code != "CLSD" && c.CRMCaseStatus.Code != "RES" && c.CRMCaseStatus.Code != "CAN")).Count()),
           AssignedCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "ASS" || c.CRMCaseStatus.Code == "REAS")).Count()),
           OverdueCount = (_context.CRMCases.Where(c => ((c.IsCallCenterCRMCase == false && c.CRMCaseStatus.Code != "CLSD" && c.CRMCaseStatus.Code != "RES" && c.CRMCaseStatus.Code != "CAN") || (c.IsCallCenterCRMCase == true && (c.CRMCaseStatus.Code == "ASS" || c.CRMCaseStatus.Code == "REAS"))) && (c.Created.AddHours(72) < DateTimeOffset.Now)).Count()),
           NewCount = (_context.CRMCases.Where(c => c.CRMCaseStatus.Code == "NW" && c.IsCallCenterCRMCase == false).Count()),
           ClosedCount = (_context.CRMCases.Where(c => c.CRMCaseStatus.Code == "CLSD").Count()),
        };
        var result = await (from reg in _context.Regions.Where(c => c.IsPrimary && c.IsActive)
                            orderby reg.SortId
                            select new CrmCaseStatusCountResponse
                            {
                                Region = reg,
                                AssignedCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "ASS" || c.CRMCaseStatus.Code == "REAS") && c.RegionId == reg.Id).Count()),
                                OpenCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code != "CLSD" && c.CRMCaseStatus.Code != "RES" && c.CRMCaseStatus.Code != "CAN") && c.RegionId == reg.Id).Count()),
                                NewCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "NW" && c.IsCallCenterCRMCase == false) && c.RegionId == reg.Id).Count()),
                                OverdueCount = _context.CRMCases.Where(c => ((c.IsCallCenterCRMCase == false && c.CRMCaseStatus.Code != "CLSD" && c.CRMCaseStatus.Code != "RES" && c.CRMCaseStatus.Code != "CAN") || (c.IsCallCenterCRMCase == true && (c.CRMCaseStatus.Code == "ASS" || c.CRMCaseStatus.Code == "REAS"))) && c.RegionId == reg.Id && (c.Created.AddHours(72) < DateTimeOffset.Now)).Count(),
                                ResolvedCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "RES") && c.RegionId == reg.Id).Count()),
                                ClosedCount = (_context.CRMCases.Where(c => (c.CRMCaseStatus.Code == "CLSD") && c.RegionId == reg.Id).Count())
                            }).ToListAsync();


        TotalResult.CrmCaseStatusCountResponses = result;
        return TotalResult;
    }

    //public async Task<OMSResponse> GetCaseOverviewByIdAsync(Guid caseId)
    //{
    //    return await _mediator.Send(new GetCaseOverviewByIdQuery(caseId));
    //}
    #endregion

}