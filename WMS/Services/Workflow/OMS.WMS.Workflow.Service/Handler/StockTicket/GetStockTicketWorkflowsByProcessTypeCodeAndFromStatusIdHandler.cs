using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Workflow.Service.Core.Interfaces;
using OMS.WMS.Workflow.Service.Query.StockTicket;

namespace OMS.WMS.Workflow.Service.Handler.StockTicket;

public class GetStockTicketWorkflowsByProcessTypeCodeAndFromStatusIdHandler : IRequestHandler<GetStockTicketWorkflowsByProcessTypeCodeAndFromStatusIdQuery, OMSResponse>
{
    private readonly IWorkflowService _workflowService;

    public GetStockTicketWorkflowsByProcessTypeCodeAndFromStatusIdHandler(IWorkflowService workflowService)
    {
        _workflowService = workflowService;
    }

    public async Task<OMSResponse> Handle(GetStockTicketWorkflowsByProcessTypeCodeAndFromStatusIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _workflowService.GetStockTicketWorkflowsByProcessTypeCodeAndFromStatusId(query.ProcessTypeCode, query.FromStatusId);
        return OMSResponse.CustomExistsResponse(data);
    }
}