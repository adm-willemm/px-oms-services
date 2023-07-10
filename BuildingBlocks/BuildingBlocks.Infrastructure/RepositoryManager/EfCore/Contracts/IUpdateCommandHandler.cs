namespace BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts
{
    public interface IUpdateCommandHandler<TReturn, TCommand> : ICommandHandler<TReturn, TCommand>
    where TCommand : ICommand
    {
    }
}
