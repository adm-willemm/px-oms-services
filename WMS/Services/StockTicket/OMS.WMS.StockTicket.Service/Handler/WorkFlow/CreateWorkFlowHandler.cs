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

namespace OMS.WMS.StockTicket.Service.Handler.WorkFlow
{
    public class CreateWorkFlowHandler : IRequestHandler<CreateWorkFlowCommand, OMSResponse>
    {
        IWorkFlowService _workFlowService;
        public CreateWorkFlowHandler(IWorkFlowService workFlowService)
        {
            _workFlowService = workFlowService;
        }

        public async Task<OMSResponse> Handle(CreateWorkFlowCommand request, CancellationToken cancellationToken)
        {
            var instance = await _workFlowService.CreateWorkFlow(request.workFlow.Adapt<BuildingBlocks.Domain.Entities.Workflow>());

            if (instance != null)
                return OMSResponse.SuccessResponse(instance);

            return OMSResponse.CustomResponse(false);
        }
    }
}
