using BuildingBlocks.Domain.Models.Configuration;
using Microsoft.Extensions.Options;
using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardActivity;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardActivityItemResponse;
using OMS.WMS.CaseManagement.Service.Models.Input;
using OMS.WMS.CaseManagement.Service.Models.Output;
using OMS.WMS.Company.Service.Query.Company;
using Rotativa.AspNetCore;
using SharpCompress.Common;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PrintController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly AppSettings _appSettingsConfig;
        public PrintController(IMediator mediator, IOptions<AppSettings> appSettingsConfig)
        {
            _mediator = mediator;
            _appSettingsConfig = appSettingsConfig.Value;
        }

        /// <summary>
        /// Print a CRM jobCard Overview by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM jobCard.</param>
        /// <returns>The CRM jobCard Overview.</returns>
        [HttpGet("JobCardOverviewByJobCardId/{id}")]        
        public async Task<IActionResult> JobCardOverviewByJobCardId(Guid id)
        {
            var jobCard = await _mediator.Send(new GetJobCardByIdQuery(id));
            var jC = (JobCardOutputModel)jobCard.ResponseData;

            var jobCardActivityItemResponses = await _mediator.Send(new GetJobCardActivityItemResponsesByJobCardIdQuery(id));
            var jCAURS = (List<JobCardActivityItemResponse>)jobCardActivityItemResponses.ResponseData;

            var jobCardActivity = await _mediator.Send(new GetJobCardActivityByJobCardTypeIdQuery(jC.JobCardTypeId));
            var jCAS = (JobCardActivity)jobCardActivity.ResponseData;

            var jCAudit = await _mediator.Send(new GetJobCardAuditWithStatusChangesByIdQuery(id));
            var jCA = (List<JobCardAuditWithStatusChangesResponse>)jCAudit.ResponseData;

            var crmCase = await _mediator.Send(new GetCaseByIdQuery(jC.CRMCaseId));
            var jobCardCase = (CRMCase)crmCase.ResponseData;

            var jobCardOverview = new JobCardOverview()
            {
                JobCard = jC,
                JobCardActivityItemResponses = jCAURS,
                JobCardActivity = jCAS,
                JobCardAudit = jCA,
                JobCardCase = jobCardCase
            };

            List<JobCardOverviewDocument> documents = new List<JobCardOverviewDocument>();

            foreach(var response in jobCardOverview?.JobCardActivityItemResponses)
            {
                foreach (var responseDoc in response.JobCardActivityItemResponseDocuments)
                {

                    using (HttpClient client = new HttpClient())
                    {
                        var filePath = _appSettingsConfig.DocumentAPIUrl + "/utility-api/api/document/download/getdocumentbyid/" + responseDoc.DocumentId.ToString();
                        using (var responsed = await client.GetAsync(filePath, HttpCompletionOption.ResponseContentRead))
                        {
                            if (responsed.IsSuccessStatusCode)
                            {
                                var file = await responsed.Content.ReadAsByteArrayAsync();
                                if (file != null)
                                {
                                    documents.Add(new JobCardOverviewDocument()
                                    {
                                        JobCardActivityItemId = response.JobCardActivityItemId,
                                        Base64Document = "data:" + responseDoc.Document?.MimeType +  ";base64," + Convert.ToBase64String(file)
                                    });
                                }
                            }
                            else
                            {
                                throw new Exception("Could Read File: " + filePath);
                            }
                        }
                    }                   
                }
            }

            jobCardOverview.JobCardOverviewDocuments = documents;

            int startedOdometre = 0;
            int lastOdometre = 0;
            int total = 0;

            foreach (var audit in jobCardOverview.JobCardAudit.OrderByDescending(c => c.JobCardStatusChange.Created))
            {
                if (audit.JobCardStatusChange.JobCardStatus.Code == "STD")
                {
                    startedOdometre = (audit.JobCardStatusChange.ODOReading != null)? Convert.ToInt16(audit.JobCardStatusChange.ODOReading) : 0;
                }

                if (audit.JobCardStatusChange.JobCardStatus.Code == "ARR")
                {
                    lastOdometre = (audit.JobCardStatusChange.ODOReading != null)? Convert.ToInt16(audit.JobCardStatusChange.ODOReading) : 0;
                    total = total +  (lastOdometre - startedOdometre);
                }
            }

            jobCardOverview.TotalKmTravelled = total;

            return new ViewAsPdf("JobCardOverviewAsPDFCSSV2", jobCardOverview)
            {
                FileName = "JobCardOverview-" + jC.JobCardCaseDetail?.ReferenceNo + ".pdf"
            };
        }
    }
}
