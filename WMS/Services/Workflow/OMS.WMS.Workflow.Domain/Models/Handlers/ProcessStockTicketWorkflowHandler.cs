namespace OMS.WMS.Workflow.Domain.Models.Handlers;

using MediatR;

using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.Workflow.Domain.Models.Commands;

public class ProcessStockTicketWorkflowHandler : IRequestHandler<ProcessStockTicketWorkflowCommand, OMSResponse>
{
    private readonly Services.IStockTicketWorkflowService _stockTicketWorkflowService;
    public ProcessStockTicketWorkflowHandler(Services.IStockTicketWorkflowService stwfsvc)
    {
        _stockTicketWorkflowService = stwfsvc;
    }

    public async Task<OMSResponse> Handle(ProcessStockTicketWorkflowCommand cmd, CancellationToken cancellationToken)
    {
        if (await _stockTicketWorkflowService.ProcessWorkflow(cmd, cancellationToken))
            return OMSResponse.CustomResponse(true);

        return OMSResponse.CustomResponse(false);
    }
}