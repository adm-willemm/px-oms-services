namespace BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts
{
    public interface ICreateCommandHandler<TReturn, TCommand> : ICommandHandler<TReturn, TCommand>
    where TCommand : ICommand
    {
    }
}
