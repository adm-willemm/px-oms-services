using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Workflow.Domain.Models.Queries;
using OMS.WMS.Workflow.Domain.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.Company.Service.Handler.WorkFlow
{
    public class GetAllCompanyWorkFlowsHandler : IRequestHandler<GetAllCompanyWorkFlowsQuery, OMSResponse>
    {
        ICompanyWorkflowService _CompanyWorkflowService;
        public GetAllCompanyWorkFlowsHandler(ICompanyWorkflowService CompanyWorkflowService)
        {
            _CompanyWorkflowService = CompanyWorkflowService;
        }

        public async Task<OMSResponse> Handle(GetAllCompanyWorkFlowsQuery request, CancellationToken cancellationToken)
        {
            var response = await _CompanyWorkflowService.GetAllCompanyWorkFlows(request.pagination, request.Filter, cancellationToken);
            var data = response.EntityData?.Adapt<List<CompanyWorkflowDto>>();

            return OMSResponse.CustomExistsResponse(
                        new
                        {
                            Data = data,
                            CurrentPage = request.pagination.Page,
                            request.pagination.PageSize,
                            OrderBy = request.pagination.SortBy,
                            TotalPages = (int)Math.Ceiling(response.TotalCount / (double)request.pagination.PageSize)
                        });
        }
    }
}
