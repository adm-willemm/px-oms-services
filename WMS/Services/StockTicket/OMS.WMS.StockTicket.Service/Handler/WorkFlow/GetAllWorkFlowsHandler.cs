using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.StockTicket.Service.Interface;
using OMS.WMS.StockTicket.Service.Query.WorkFlow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.StockTicket.Service.Handler.WorkFlow
{
    public class GetAllWorkFlowsHandler : IRequestHandler<GetAllWorkFlowsQuery, OMSResponse>
    {
        IWorkFlowService _workFlowService;
        public GetAllWorkFlowsHandler(IWorkFlowService workFlowService)
        {
            _workFlowService = workFlowService;
        }

        public async Task<OMSResponse> Handle(GetAllWorkFlowsQuery request, CancellationToken cancellationToken)
        {
            var response = await _workFlowService.GetAllWorkFlows(request.pagination, request.Filter, cancellationToken);
            var data = response.EntityData?.Adapt<List<StockTicketDto>>();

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
