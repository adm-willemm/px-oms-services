namespace BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts;

public interface ICommandHandler<TReturn, TCommand>
    where TCommand : ICommand
{
    Task<TReturn> HandleAsync(TCommand command);
}
