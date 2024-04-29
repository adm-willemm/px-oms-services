
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Workflow.Domain.Services;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetStockTicketWorkflowByIdHandler : MediatR.IRequestHandler<Queries.GetStockTicketWorkflowByIdQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly IStockTicketWorkflowService _stockTicketWorkflowService;

    public GetStockTicketWorkflowByIdHandler(IStockTicketWorkflowService stockTicketWorkflowService)
    {
        _stockTicketWorkflowService = stockTicketWorkflowService;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Queries.GetStockTicketWorkflowByIdQuery query, CancellationToken token)
    {
        var stockTicketWorkflow = await _stockTicketWorkflowService.GetStockTicketWorkflowById(query.Id);
        if (stockTicketWorkflow != null)
            return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(true, stockTicketWorkflow);

        return OMSResponse.CustomResponse(false);
    }
}
