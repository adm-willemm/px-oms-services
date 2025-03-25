using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.StockTicket.Data;
using OMS.WMS.StockTicket.Service.Interface;
using OMS.WMS.StockTicket.Service.Query.WorkFlow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.StockTicket.Service.Handler.WorkFlow
{
    public class UpdateWorkFlowHandler : IRequestHandler<UpdateWorkFlowCommand, OMSResponse>
    {
        private readonly IWorkFlowService _workFlowService;
        public UpdateWorkFlowHandler(IWorkFlowService workFlowService)
        {
            _workFlowService = workFlowService;
        }

        public async Task<OMSResponse> Handle(UpdateWorkFlowCommand query, CancellationToken cancellationToken)
        {
            if (await _workFlowService.GetWorkFlowById(query.workFlow.Id) == null)
                return OMSResponse.CustomExistsResponse(query.workFlow, "Could not find a Person record to update!");

            if (await _workFlowService.UpdateWorkFlow(query.workFlow.Adapt<BuildingBlocks.Domain.Entities.Workflow>()))
                return OMSResponse.SuccessResponse(query.workFlow);

            return OMSResponse.CustomResponse(false);
        }
    }
}
