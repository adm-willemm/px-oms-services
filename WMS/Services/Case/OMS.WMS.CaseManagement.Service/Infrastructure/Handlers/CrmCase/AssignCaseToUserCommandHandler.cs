using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Configuration;
using Microsoft.Extensions.Options;
using OMS.WMS.Email.Service.Core.Implementation;
using OMS.WMS.Email.Service.Core.Interfaces;
using System.Runtime.Intrinsics.Arm;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class AssignCaseToUserCommandHandler : IRequestHandler<AssignCaseToUserCommand, OMSResponse>
{
    private readonly ICRMCaseService _crmCaseService;
    private readonly IEmailService _emailService;

    private readonly IRepositoryService<Person> _personRepository;
    private readonly AppSettings _appSettingsConfig;
    private readonly IJobCardService _jobCardService;
    public AssignCaseToUserCommandHandler(ICRMCaseService crmCaseService, IEmailService emailService, IRepositoryService<Person> personRepository, IOptions<AppSettings> appSettingsConfig, IJobCardService jobCardService)
    {
        _crmCaseService = crmCaseService;
        _emailService = emailService;
        _personRepository = personRepository;
        _appSettingsConfig = appSettingsConfig.Value;
        _jobCardService = jobCardService;
    }

    public async Task<OMSResponse> Handle(AssignCaseToUserCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var caseAssgnInput = command.AssignCaseToUserInputModel;
        var existingCase = context.Items["crmCase"];
        

        if (existingCase.IsNotNull())
        {
            var castedCase = (CRMCase)existingCase;

            var existingAssgn = await _crmCaseService.GetCaseAssignedToUserAsync(caseAssgnInput.CaseId);

            if (existingAssgn.IsNotNull() && existingAssgn.CRMCaseId == caseAssgnInput.CaseId && existingAssgn.PersonId == caseAssgnInput.AssignToUserId)
            {
                return OMSResponse.UpdateResponse(new SpResponse() { Code = 200, Message = "Team is already assigned to this case", Success = false });
            }
            else if (existingAssgn != null && existingAssgn.CRMCaseId == caseAssgnInput.CaseId)
            {
                existingAssgn.PersonId = caseAssgnInput.AssignToUserId;
                castedCase.CRMCaseStatusId = 12;
            }


            castedCase.CRMCaseAssignedToUser = new CRMCaseAssignedToUser
            {
                CRMCaseId = caseAssgnInput.CaseId,
                PersonId = caseAssgnInput.AssignToUserId,
                Created = DateTimeOffset.Now

            };

            var statusChange = new CRMCaseStatusChange
            {
                IsActive = true,
                CRMCaseId = caseAssgnInput.CaseId,
                CRMCaseStatusId = castedCase.CRMCaseStatusId != null ? castedCase.CRMCaseStatusId.Value : 1,
                Comment = caseAssgnInput.Comment,
                Created = DateTimeOffset.Now,
                CreatedBy = caseAssgnInput.CreatedBy,
                AssignedToUserId = caseAssgnInput.AssignToUserId,
                IsDeleted = false
            };

            if (existingAssgn.IsNotNull())
            {
                if (castedCase.CRMCaseStatusId == (int)CrmCaseStatusEnum.ReAssign)
                {
                    statusChange.CRMCaseStatusId = (int)CrmCaseStatusEnum.ReAssign;
                    castedCase.CRMCaseStatusChanges.Add(statusChange);                    
                    operation = await _crmCaseService.UpdateCaseAssignedToUserAsync(caseAssgnInput.Adapt(existingAssgn), castedCase);
                    operation.Message = "Case Successfully Reassigned to User";

                    if (caseAssgnInput.AssignToUserId != null)
                    {
                        var assignedPerson = await _personRepository.GetByKeyAsync(c => c.Id == caseAssgnInput.AssignToUserId);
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
                                        ReferenceNo = castedCase.ReferenceNo,
                                        CaseReferenceNo = castedCase.ReferenceNo,
                                        CaseId = castedCase.Id.ToString(),
                                        Description = castedCase.Description,
                                        ProblemDetail = castedCase.ProblemDetail,
                                        DateLogged = castedCase.Created.ToString(),
                                        AssignedToFA = assignedPerson.FirstName + " " + assignedPerson.Surname,
                                        TemplateName = "CRMCaseAssignedToFA",
                                        WebsiteLink = _appSettingsConfig.WebsiteUrl,
                                        CaseLink = (castedCase.IsCallCenterCRMCase == false) ? _appSettingsConfig.WebsiteUrl + "/crm-cases/" + castedCase.Id.ToString() + "/details" :
                                                    _appSettingsConfig.WebsiteUrl + "/call-center-service-cases/" + castedCase.Id.ToString() + "/details",
                                        TemplatePath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.EmailNotificationTemplatesPath,
                                        LogoPath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.ImagesPath
                                    });
                                }
                            }
                        }
                    }

                    var existingJobCards = await _jobCardService.GetJobCardsByCRMCaseIdAsync(caseAssgnInput.CaseId);

                    foreach (var jobCard in existingJobCards)
                    {
                        var statusJobCardChange = new JobCardStatusChange
                        {
                            IsActive = true,
                            JobCardId = jobCard.Id,
                            JobCardStatusId = (int)JobCardStatusEnum.Assigned,
                            SortId = 1,
                            Created = DateTimeOffset.Now,
                            CreatedBy = caseAssgnInput.CreatedBy,
                            Modified = DateTimeOffset.Now,
                            AssignedToId = caseAssgnInput.AssignToUserId,
                            ModifiedBy = caseAssgnInput.CreatedBy,
                        };

                        jobCard.AssignedToId = caseAssgnInput.AssignToUserId;
                        jobCard.ModifiedBy = caseAssgnInput.CreatedBy;
                        jobCard.Modified = DateTimeOffset.Now;
                        jobCard.CurrentStatusId = (int)JobCardStatusEnum.Assigned;
                        jobCard.JobCardStatusChanges.Add(statusJobCardChange);

                        await _jobCardService.UpdateJobCardAsync(jobCard);
                    }

                    return OMSResponse.UpdateResponse(operation);
                }
                else
                {
                    statusChange.CRMCaseStatusId = (int)CrmCaseStatusEnum.ReAssign;
                    castedCase.CRMCaseStatusId = (int)CrmCaseStatusEnum.ReAssign;
                    castedCase.CRMCaseStatusChanges.Add(statusChange);
                    castedCase.CurrentStatusId = castedCase.CRMCaseStatusId != null ? castedCase.CRMCaseStatusId.Value : 1;
                    await _crmCaseService.UpdateCaseAsync(castedCase);

                    if (caseAssgnInput.AssignToUserId != null)
                    {
                        var assignedPerson = await _personRepository.GetByKeyAsync(c => c.Id == caseAssgnInput.AssignToUserId);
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
                                        ReferenceNo = castedCase.ReferenceNo,
                                        CaseReferenceNo = castedCase.ReferenceNo,
                                        CaseId = castedCase.Id.ToString(),
                                        Description = castedCase.Description,
                                        ProblemDetail = castedCase.ProblemDetail,
                                        DateLogged = castedCase.Created.ToString(),
                                        AssignedToFA = assignedPerson.FirstName + " " + assignedPerson.Surname,
                                        TemplateName = "CRMCaseAssignedToFA",
                                        WebsiteLink = _appSettingsConfig.WebsiteUrl,
                                        CaseLink = (castedCase.IsCallCenterCRMCase == false) ? _appSettingsConfig.WebsiteUrl + "/crm-cases/" + castedCase.Id.ToString() + "/details" :
                                                               _appSettingsConfig.WebsiteUrl + "/call-center-service-cases/" + castedCase.Id.ToString() + "/details",
                                        TemplatePath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.EmailNotificationTemplatesPath,
                                        LogoPath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.ImagesPath
                                    });
                                }
                            }
                        }
                    }

                    var existingJobCards = await _jobCardService.GetJobCardsByCRMCaseIdAsync(caseAssgnInput.CaseId);

                    foreach (var jobCard in existingJobCards)
                    {
                        var statusJobCardChange = new JobCardStatusChange
                        {
                            IsActive = true,
                            JobCardId = jobCard.Id,
                            JobCardStatusId = (int)JobCardStatusEnum.ReAssigned,
                            SortId = 1,
                            Created = DateTimeOffset.Now,
                            CreatedBy = caseAssgnInput.CreatedBy,
                            Modified = DateTimeOffset.Now,
                            ModifiedBy = caseAssgnInput.CreatedBy,
                            AssignedToId = caseAssgnInput.AssignToUserId,
                        };

                        jobCard.AssignedToId = caseAssgnInput.AssignToUserId;
                        jobCard.ModifiedBy = caseAssgnInput.CreatedBy;
                        jobCard.Modified = DateTimeOffset.Now;
                        jobCard.CurrentStatusId = (int)JobCardStatusEnum.ReAssigned;
                        jobCard.JobCardStatusChanges.Add(statusJobCardChange);

                        await _jobCardService.UpdateJobCardAsync(jobCard);
                    }

                    return OMSResponse.UpdateResponse(new SpResponse() { Code = 200, Data = castedCase, Message = "Case Successfully Reassigned to User", Success = true });
                }
            }
            else
            {
                var newCRMCaseAssignedToUser = new CRMCaseAssignedToUser()
                {
                   CRMCaseId = caseAssgnInput.CaseId, PersonId = caseAssgnInput.AssignToUserId, Created = DateTimeOffset.Now
                };

                operation = await _crmCaseService.AddCaseAssignedToUserAsync(newCRMCaseAssignedToUser, castedCase);

                statusChange.CRMCaseStatusId = (int)CrmCaseStatusEnum.Assigned;
                castedCase.CRMCaseStatusId = (int)CrmCaseStatusEnum.Assigned;
                castedCase.CRMCaseStatusChanges.Add(statusChange);
                castedCase.CurrentStatusId = castedCase.CRMCaseStatusId != null ? castedCase.CRMCaseStatusId.Value : 1;
                await _crmCaseService.UpdateCaseAsync(castedCase);
                operation.Message = "Case Successfully Assigned to User";

                if (caseAssgnInput.AssignToUserId != null)
                {
                    var assignedPerson = await _personRepository.GetByKeyAsync(c => c.Id == caseAssgnInput.AssignToUserId);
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
                                    ReferenceNo = castedCase.ReferenceNo,
                                    CaseReferenceNo = castedCase.ReferenceNo,
                                    CaseId = castedCase.Id.ToString(),
                                    Description = castedCase.Description,
                                    ProblemDetail = castedCase.ProblemDetail,
                                    DateLogged = castedCase.Created.ToString(),
                                    AssignedToFA = assignedPerson.FirstName + " " + assignedPerson.Surname,
                                    TemplateName = "CRMCaseAssignedToFA",
                                    WebsiteLink = _appSettingsConfig.WebsiteUrl,
                                    CaseLink = (castedCase.IsCallCenterCRMCase == false) ? _appSettingsConfig.WebsiteUrl + "/crm-cases/" + castedCase.Id.ToString() + "/details" :
                                                                _appSettingsConfig.WebsiteUrl + "/call-center-service-cases/" + castedCase.Id.ToString() + "/details",
                                    TemplatePath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.EmailNotificationTemplatesPath,
                                    LogoPath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.ImagesPath
                                });
                            }
                        }
                    }
                }

                return OMSResponse.UpdateResponse(operation);
            }
        } 
        return OMSResponse.UpdateResponse(operation);
    }
}

