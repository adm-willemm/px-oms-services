namespace BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts
{
    public interface IDeleteCommandHandler<TReturn, TCommand> : ICommandHandler<TReturn, TCommand>
    where TCommand : ICommand
    {
    }
}
