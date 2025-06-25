using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Configuration;
using Microsoft.Extensions.Options;
using OMS.WMS.CaseManagement.Service.Contract;
using OMS.WMS.Email.Service.Core.Interfaces;
using System.Runtime.Intrinsics.Arm;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class AssignCaseToTeamCommandHandler : IRequestHandler<AssignCaseToTeamCommand, OMSResponse>
{
    private readonly ICRMCaseService _crmCaseService;

    private readonly IEmailService _emailService;

    private readonly ICrmTeamService _crmTeamService;
    private readonly AppSettings _appSettingsConfig;
    public AssignCaseToTeamCommandHandler(ICRMCaseService crmCaseService, IEmailService emailService, ICrmTeamService crmTeamService, IOptions<AppSettings> appSettingsConfig)
    {
        _crmCaseService = crmCaseService;
        _emailService = emailService;
        _crmTeamService = crmTeamService;
        _appSettingsConfig = appSettingsConfig.Value;

    }

    public async Task<OMSResponse> Handle(AssignCaseToTeamCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var caseAssgnInput = command.AssignCaseToTeamInputModel;
        var existingCase = context.Items["crmCase"];

        if (existingCase.IsNotNull())
        {
            var castedCase = (CRMCase)existingCase;

            var existingAssgn = await _crmCaseService.GetCaseAssignedToTeamAsync(caseAssgnInput.CaseId);

            if (existingAssgn.IsNotNull() && existingAssgn.CRMCaseId == caseAssgnInput.CaseId && existingAssgn.CRMTeamId == caseAssgnInput.AssignToTeamId)
            {
                return OMSResponse.UpdateResponse(new SpResponse() { Code = 200, Message = "Team is already assigned to this case", Success = false });
            }
            else if (existingAssgn != null && existingAssgn.CRMCaseId == caseAssgnInput.CaseId)
            {
                existingAssgn.CRMTeamId = caseAssgnInput.AssignToTeamId;
                existingAssgn.Created = DateTimeOffset.Now;
                castedCase.CRMCaseStatusId = 12;
            }


            castedCase.CRMCaseAssignedToTeam = new CRMCaseAssignedToTeam
            {
                CRMCaseId = caseAssgnInput.CaseId,
                CRMTeamId = caseAssgnInput.AssignToTeamId,
                Created = DateTimeOffset.Now
            };

            var statusChange = new CRMCaseStatusChange
            {
                IsActive = true,
                CRMCaseId = caseAssgnInput.CaseId,
                CRMCase = castedCase,
                CRMCaseStatusId = castedCase.CRMCaseStatusId != null ? castedCase.CRMCaseStatusId.Value : 1,
                Comment = caseAssgnInput.Comment,
                Created = DateTimeOffset.Now,
                CreatedBy = caseAssgnInput.CreatedBy,
                IsDeleted = false
            };

            if (existingAssgn.IsNotNull())
            {
                if (castedCase.CRMCaseStatusId == (int)CrmCaseStatusEnum.ReAssign)
                {
                    statusChange.CRMCaseStatusId = (int)CrmCaseStatusEnum.ReAssign;
                    castedCase.CRMCaseStatusChanges.Add(statusChange);
                    operation = await _crmCaseService.UpdateCaseAssignedToTeamAsync(caseAssgnInput.Adapt(existingAssgn), castedCase);
                    operation.Message = "Case Successfully Reassigned to Team";

                    var assignedteam = await _crmTeamService.GetCrmTeamByIdAsync(caseAssgnInput.AssignToTeamId);
                    if (assignedteam != null)
                    {
                        if (assignedteam.Email != null)
                        {
                            if (_appSettingsConfig.SendNotification == true)
                            {
                                var result = await _emailService.SendEmail(new Email.Data.SingleEmailModel()
                                {
                                    ToRecipient = assignedteam.Email,
                                    Subject = "Case Reassigned To Team"//,
                                                                       //Body = "<b>OMS CRM Case:</b>" + "</br> " + "Case Reference No: " + castedCase.ReferenceNo + "</br> " + "Description: " + castedCase.Description + "</br> " + "Problem Detail: " + castedCase.ProblemDetail + "</br> " + "Date Created: " + castedCase.Created.ToString()
                                                                       // + "</br> " + "Assigned Team: " + assignedteam.Description + "</br> "


                                }, new Email.Data.EmailDataModel()
                                {
                                    CaseReferenceNo = castedCase.ReferenceNo,
                                    CaseId = castedCase.Id.ToString(),
                                    Description = castedCase.Description,
                                    ProblemDetail = castedCase.ProblemDetail,
                                    DateLogged = castedCase.Created.ToString(),
                                    AssignedTeam = assignedteam.Description,
                                    TemplateName = "CRMCaseAssignedToTeam",
                                    WebsiteLink = _appSettingsConfig.WebsiteUrl,
                                    CaseLink = (castedCase.IsCallCenterCRMCase == false) ? _appSettingsConfig.WebsiteUrl + "/crm-cases/" + castedCase.Id.ToString() + "/details" :
                                                _appSettingsConfig.WebsiteUrl + "/call-center-service-cases/" + castedCase.Id.ToString() + "/details",
                                    TemplatePath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.EmailNotificationTemplatesPath,
                                    LogoPath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.ImagesPath
                                });
                            }
                        }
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

                    var assignedteam = await _crmTeamService.GetCrmTeamByIdAsync(caseAssgnInput.AssignToTeamId);
                    if (assignedteam != null)
                    {
                        if (assignedteam.Email != null)
                        {
                            if (_appSettingsConfig.SendNotification == true)
                            {
                                var result = await _emailService.SendEmail(new Email.Data.SingleEmailModel()
                                {
                                    ToRecipient = assignedteam.Email,
                                    Subject = "Case Reassigned To Team",
                                    //Body = "<b>OMS CRM Case:</b>" + "</br> " + "Case Reference No: " + castedCase.ReferenceNo + "</br> " + "Description: " + castedCase.Description + "</br> " + "Problem Detail: " + castedCase.ProblemDetail + "</br> " + "Date Created: " + castedCase.Created.ToString()
                                    //+ "</br> " + "Assigned Team: " + assignedteam.Description + "</br> "

                                }, new Email.Data.EmailDataModel()
                                {
                                    CaseReferenceNo = castedCase.ReferenceNo,
                                    CaseId = castedCase.Id.ToString(),
                                    Description = castedCase.Description,
                                    ProblemDetail = castedCase.ProblemDetail,
                                    DateLogged = castedCase.Created.ToString(),
                                    AssignedTeam = assignedteam.Description,
                                    TemplateName = "CRMCaseAssignedToTeam",
                                    WebsiteLink = _appSettingsConfig.WebsiteUrl,
                                    CaseLink = (castedCase.IsCallCenterCRMCase == false) ? _appSettingsConfig.WebsiteUrl + "/crm-cases/" + castedCase.Id.ToString() + "/details" :
                                            _appSettingsConfig.WebsiteUrl + "/call-center-service-cases/" + castedCase.Id.ToString() + "/details",
                                    TemplatePath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.EmailNotificationTemplatesPath,
                                    LogoPath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.ImagesPath
                                });
                            }
                        }
                    }

                    return OMSResponse.UpdateResponse(new SpResponse() { Code = 200, Data = castedCase, Message = "Case Successfully Reassigned to Team", Success = true });
                }

            }
            else
            {
                statusChange.CRMCaseStatusId = (int)CrmCaseStatusEnum.Assigned;
                castedCase.CRMCaseStatusId = (int)CrmCaseStatusEnum.Assigned;
                castedCase.CRMCaseStatusChanges.Add(statusChange);
                castedCase.CurrentStatusId = castedCase.CRMCaseStatusId != null ? castedCase.CRMCaseStatusId.Value : 1;
                await _crmCaseService.UpdateCaseAsync(castedCase);

                var assignedteam = await _crmTeamService.GetCrmTeamByIdAsync(caseAssgnInput.AssignToTeamId);
                if (assignedteam != null)
                {
                    if (assignedteam.Email != null)
                    {
                        if (_appSettingsConfig.SendNotification == true)
                        {
                            var result = await _emailService.SendEmail(new Email.Data.SingleEmailModel()
                            {
                                ToRecipient = assignedteam.Email,
                                Subject = "Case Assigned To Team",
                                //Body = "<b>OMS CRM Case:</b>" + "</br> " + "Case Reference No: " + castedCase.ReferenceNo + "</br> " + "Description: " + castedCase.Description  + "</br> " + "Problem Detail: " + castedCase.ProblemDetail + "</br> " + "Date Created: " + castedCase.Created.ToString()+ "</br> " + "Assigned Team: " + assignedteam.Description

                            }, new Email.Data.EmailDataModel()
                            {
                                CaseReferenceNo = castedCase.ReferenceNo,
                                CaseId = castedCase.Id.ToString(),
                                Description = castedCase.Description,
                                ProblemDetail = castedCase.ProblemDetail,
                                DateLogged = castedCase.Created.ToString(),
                                AssignedTeam = assignedteam.Description,
                                TemplateName = "CRMCaseAssignedToTeam",
                                WebsiteLink = _appSettingsConfig.WebsiteUrl,
                                CaseLink = (castedCase.IsCallCenterCRMCase == false) ? _appSettingsConfig.WebsiteUrl + "/crm-cases/" + castedCase.Id.ToString() + "/details" :
                                        _appSettingsConfig.WebsiteUrl + "/call-center-service-cases/" + castedCase.Id.ToString() + "/details",
                                TemplatePath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.EmailNotificationTemplatesPath,
                                LogoPath = _appSettingsConfig.WebsiteUrl + _appSettingsConfig.ImagesPath
                            });
                        }
                    }
                }

                return OMSResponse.UpdateResponse(new SpResponse() { Code = 200, Data = castedCase, Message = "Case Successfully Assigned to Team", Success = true });
            }

        }
        return OMSResponse.UpdateResponse(operation);
    }
}

