
namespace OMS.WMS.Data.Interfaces;

public interface ICommandHandler<TReturn, TCommand>
    where TCommand : ICommand
{
    Task<TReturn> HandleAsync(TCommand command);
}
