using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Data.Interfaces
{
    public interface ICreateCommandHandler<TReturn, TCommand> : ICommandHandler<TReturn, TCommand>
    where TCommand : ICommand
    {
    }
}
