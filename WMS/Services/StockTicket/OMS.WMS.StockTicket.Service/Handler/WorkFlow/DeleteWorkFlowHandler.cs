using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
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
    public class DeleteWorkFlowHandler : IRequestHandler<DeleteWorkFlowCommand, OMSResponse>
    {
        private readonly IWorkFlowService _workFlowService;
        public DeleteWorkFlowHandler(IWorkFlowService workFlowService)
        {
            _workFlowService = workFlowService;
        }

        public async Task<OMSResponse> Handle(DeleteWorkFlowCommand query, CancellationToken cancellationToken)
        {
            var instance = await _workFlowService.GetWorkFlowById(query.workFlowId);

            if (instance.IsNull())
                return OMSResponse.CustomExistsResponse(query, "Could not find a Person record to delete!");


            instance.IsDeleted = true;
            var result = await _workFlowService.UpdateWorkFlow(instance);

            return OMSResponse.CustomResponse(result);
        }
    }
}
