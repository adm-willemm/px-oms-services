using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts
{
    public interface IDeleteCommandHandler<TReturn, TCommand> : ICommandHandler<TReturn, TCommand>
    where TCommand : ICommand
    {
    }
}
