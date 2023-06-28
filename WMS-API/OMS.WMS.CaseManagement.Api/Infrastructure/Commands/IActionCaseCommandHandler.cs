using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands
{
    public interface IActionCaseCommandHandler : ICommandHandler<bool, ActionCaseCommand>
    {
    }
}
