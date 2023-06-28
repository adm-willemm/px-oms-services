using BuildingBlocks.Domain.Entities.StockTicketEntities.Workflow;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts;

namespace OMS.WMS.Services.StockTicketService;

public interface IWorkflowService : IBaseService<Workflow>
{
}
