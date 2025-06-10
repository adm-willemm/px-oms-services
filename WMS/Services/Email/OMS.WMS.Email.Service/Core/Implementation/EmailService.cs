using Azure.Core;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using FluentEmail.Core;
using MediatR;
using MongoDB.Bson;
using Newtonsoft.Json;
using OMS.WMS.Data;
using OMS.WMS.Email.Data;
using OMS.WMS.Email.Service.Command;
using OMS.WMS.Email.Service.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO.Pipelines;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Email.Service.Core.Implementation
{
    public class EmailService : IEmailService
    {
        private readonly OMSWMSDbContext _context;

        private readonly IFluentEmail _fluentEmail;
        private readonly IFluentEmailFactory _fluentEmailFactory;
        private readonly IRepositoryService<EmailLog> _emailLogRepository;
        public EmailService(IFluentEmail fluentEmail, IFluentEmailFactory fluentEmailFactory, IRepositoryService<EmailLog> emailLogRepository)
        {
            _fluentEmail = fluentEmail
            ?? throw new ArgumentNullException(nameof(fluentEmail));
            _fluentEmailFactory = fluentEmailFactory
                ?? throw new ArgumentNullException(nameof(fluentEmailFactory));
            _emailLogRepository = emailLogRepository;
        }

        public async Task<bool> SendBulkEmail(EmailModel email)
        {
            bool returnVal = false;

            List<FluentEmail.Core.Models.Address> CCAddresses = new List<FluentEmail.Core.Models.Address>();
            List<FluentEmail.Core.Models.Address> ToAddresses = new List<FluentEmail.Core.Models.Address>();
            List<FluentEmail.Core.Models.Attachment> Attachments = new List<FluentEmail.Core.Models.Attachment>();

            foreach (string to in email.ToRecipients)
            {
                FluentEmail.Core.Models.Address address = new FluentEmail.Core.Models.Address(to);
                ToAddresses.Add(address);
            }

            foreach (string cc in email.CCRecipients)
            {
                FluentEmail.Core.Models.Address address = new FluentEmail.Core.Models.Address(cc);
                CCAddresses.Add(address);
            }

            foreach (string attach in email.Attachments)
            {
                FluentEmail.Core.Models.Attachment attachment = new FluentEmail.Core.Models.Attachment();
                attachment.Filename = attach;
                Attachments.Add(attachment);
            }


            var mailSendResult = await _fluentEmailFactory
                .Create()
                .To(ToAddresses)
                .CC(CCAddresses)
                .Subject(email.Subject)
                .Body(email.Body)
                .Attach(Attachments)
                .SetFrom(email.FromEmail)
            .SendAsync();

            StringBuilder sbRecipients = new StringBuilder();
            StringBuilder sbCCs = new StringBuilder();
            foreach (string s in email.ToRecipients)
                sbRecipients.Append(s);
            
            foreach(string cc in email.CCRecipients)
                sbCCs.Append(cc);

            if (mailSendResult.Successful)
            {
                
                await SaveAuditTrail(email.Body, email.FromEmail, sbCCs.ToString(), sbRecipients.ToString(), email.Subject, "Successful", email.Template);
                returnVal = true;
            }
            else
            {
                StringBuilder sbErrors = new StringBuilder();

                foreach (string e in mailSendResult.ErrorMessages)
                    sbErrors.Append(e);
                await SaveAuditTrail(email.Body, email.FromEmail, sbCCs.ToString(), sbRecipients.ToString(), email.Subject, sbErrors.ToString(), email.Template);

                throw new Exception("Mail could not be sent: " + mailSendResult.ErrorMessages);
            }                        

            return returnVal;
        }

        public async Task<bool> SendEmail(SingleEmailModel email, EmailDataModel? emailDataModel = null)
        {
            bool returnVal = false;

            List<FluentEmail.Core.Models.Attachment> Attachments = new List<FluentEmail.Core.Models.Attachment>();

            if (email.Attachments != null && email.Attachments.Length > 0)
            {
                foreach (string attach in email.Attachments)
                {
                    FluentEmail.Core.Models.Attachment attachment = new FluentEmail.Core.Models.Attachment();
                    attachment.Filename = attach;
                    Attachments.Add(attachment);
                }
            }

            var mailSendResult = _fluentEmailFactory.Create();

            if (emailDataModel != null)
            {
                email.Body = await this.ConvertHTMLMailAsync(emailDataModel);
            }

            mailSendResult
                .To(email.ToRecipient)
                .Subject(email.Subject)
                .Body(email.Body, true)
                .Attach(Attachments);

            if (email.Attachments != null && email.Attachments.Length > 0)
                mailSendResult.Attach(Attachments);

            if (!string.IsNullOrEmpty(email.Template))
                mailSendResult.UsingTemplate(email.Template, email);

            var sendResult = await mailSendResult
                .SendAsync();


            var emailAuditLog = new EmailLog
            {
                Id = Guid.NewGuid(),
                To = email.ToRecipient,
                CC = email.ToRecipient,
                Subject = email.Subject,
                EmailBody = email.Body,
                Template = email.Template,
                From = (email.FromEmail != null)? email.FromEmail : mailSendResult.Data.FromAddress.ToString(),
            };
            
            if (sendResult.Successful)
            {
                emailAuditLog.Status = "Successful";
                await _emailLogRepository.InsertAsync(emailAuditLog);
                returnVal = true;
            }
            else
            {
                StringBuilder sbErrors = new StringBuilder();
                foreach(string e in sendResult.ErrorMessages)
                    sbErrors.Append(e);

                emailAuditLog.Status = sbErrors.ToString();

                await _emailLogRepository.InsertAsync(emailAuditLog);
                throw new Exception("Mail could not be sent: " + sendResult.ErrorMessages);
            }
            return returnVal;
        }

        private async Task<string> ConvertHTMLMailAsync(EmailDataModel emailDataModel)
        {
            string bodyMailText = string.Empty;

            if (emailDataModel.TemplateName == "CRMCaseAssignedToTeam")
            {
                string filePath = emailDataModel.TemplatePath + "/CRMCaseAssignedToTeam.html";


                using (HttpClient client = new HttpClient())
                {
                    using (var response = await client.GetAsync(filePath, HttpCompletionOption.ResponseContentRead))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            using (var stream = await response.Content.ReadAsStreamAsync())
                            using (var streamReader = new StreamReader(stream))
                            {
                                bodyMailText = await streamReader.ReadToEndAsync();
                                streamReader.Close();
                            }
                        }
                        else
                        {
                            throw new Exception("Could Not Read Email Template: " + filePath);
                        }
                    }
                }

                bodyMailText = bodyMailText.Replace("[caseReferenceNo]", emailDataModel.CaseReferenceNo).Replace("[description]", emailDataModel.Description)
                    .Replace("[problemDetail]", emailDataModel.ProblemDetail).Replace("[dateLogged]", emailDataModel.DateLogged).Replace("[assignedTeam]", emailDataModel.AssignedTeam)
                    .Replace("[caseLink]", emailDataModel.CaseLink).Replace("[websiteLink]", emailDataModel.WebsiteLink).Replace("[logoPath]", emailDataModel.LogoPath);
            }
            if (emailDataModel.TemplateName == "CRMCaseAssignedToFA")
            {
                string filePath = emailDataModel.TemplatePath + "/CRMCaseAssignedToFA.html";

                using (HttpClient client = new HttpClient())
                {
                    using (var response = await client.GetAsync(filePath, HttpCompletionOption.ResponseContentRead))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            using (var stream = await response.Content.ReadAsStreamAsync())
                            using (var streamReader = new StreamReader(stream))
                            {
                                bodyMailText = await streamReader.ReadToEndAsync();
                                streamReader.Close();
                            }
                        }
                        else
                        {
                            throw new Exception("Could Not Read Email Template: " + filePath);
                        }
                    }
                }

                bodyMailText = bodyMailText.Replace("[caseReferenceNo]", emailDataModel.CaseReferenceNo).Replace("[description]", emailDataModel.Description)
                    .Replace("[problemDetail]", emailDataModel.ProblemDetail).Replace("[dateLogged]", emailDataModel.DateLogged).Replace("[assignedFA]", emailDataModel.AssignedToFA)
                    .Replace("[caseLink]", emailDataModel.CaseLink).Replace("[websiteLink]", emailDataModel.WebsiteLink).Replace("[logoPath]", emailDataModel.LogoPath);
            }
            else if (emailDataModel.TemplateName == "CRMCaseJobCardAssignedToFA")
            {
                string filePath = emailDataModel.TemplatePath + "/CRMCaseJobCardAssignedToFA.html";

                using (HttpClient client = new HttpClient())
                {
                    using (var response = await client.GetAsync(filePath, HttpCompletionOption.ResponseContentRead))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            using (var stream = await response.Content.ReadAsStreamAsync())
                            using (var streamReader = new StreamReader(stream))
                            {
                                bodyMailText = await streamReader.ReadToEndAsync();
                                streamReader.Close();
                            }
                        }
                        else
                        {
                            throw new Exception("Could Not Read Email Template: " + filePath);
                        }
                    }
                }

                bodyMailText = bodyMailText.Replace("[referenceNo]", emailDataModel.ReferenceNo).Replace("[caseReferenceNo]", emailDataModel.CaseReferenceNo).Replace("[description]", emailDataModel.Description)
                   .Replace("[problemDetail]", emailDataModel.ProblemDetail).Replace("[dateLogged]", emailDataModel.DateLogged).Replace("[assignedFA]", emailDataModel.AssignedToFA)
                   .Replace("[jobLink]", emailDataModel.JobLink).Replace("[websiteLink]", emailDataModel.WebsiteLink).Replace("[logoPath]", emailDataModel.LogoPath);
            }
            return bodyMailText;
        }

        private async Task<bool> SaveAuditTrail(string emailBody, string from, string cc, string to, string subject, string status, string template)
        {
            string path = "EmailAuditFile.log";
            if (File.Exists(path))
            {
                await File.AppendAllTextAsync(path, DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") + "," + emailBody + "," + from + "," + to + "," + subject + "," + status + "," + template + Environment.NewLine);
            }
            else
            {
                File.Create(path);
                await File.AppendAllTextAsync(path, "Date Logged,Email Body,From,To,Subject,Status" + Environment.NewLine);
            }

            
            return true;
        }
    }
}
