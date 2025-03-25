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

namespace OMS.WMS.StockTicket.Service.Handler.WorkFlow
{
    public class GetAllStockTicketWorkFlowsHandler : IRequestHandler<GetAllStockTicketWorkFlowsQuery, OMSResponse>
    {
        IStockTicketWorkflowService _stockTicketWorkflowService;
        public GetAllStockTicketWorkFlowsHandler(IStockTicketWorkflowService stockTicketWorkflowService)
        {
            _stockTicketWorkflowService = stockTicketWorkflowService;
        }

        public async Task<OMSResponse> Handle(GetAllStockTicketWorkFlowsQuery request, CancellationToken cancellationToken)
        {
            var response = await _stockTicketWorkflowService.GetAllStockTicketWorkFlows(request.pagination, request.Filter, cancellationToken);
            var data = response.EntityData?.Adapt<List<StockTicketWorkflowDto>>();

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
