using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.StockTicket.Service.Interface;
using OMS.WMS.StockTicket.Service.Query.StockTicketItem;
using OMS.WMS.StockTicket.Service.Query.WorkFlow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.StockTicket.Service.Handler.StockTicketItem
{
    public class GetWorkFlowByIdHandler : IRequestHandler<GetWorkFlowByIdQuery, OMSResponse>
    {
        IWorkFlowService _workFlowService;
        public GetWorkFlowByIdHandler(IWorkFlowService workFlowService)
        {
            _workFlowService = workFlowService;
        }

        public async Task<OMSResponse> Handle(GetWorkFlowByIdQuery request, CancellationToken cancellationToken)
        {
            var data = await _workFlowService.GetWorkFlowById(request.workFlowId);
            return OMSResponse.CustomExistsResponse(data);
        }
    }
}
