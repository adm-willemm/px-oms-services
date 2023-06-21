using OMS.WMS.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Domain.CaseManagement.Data.Commands
{
    public interface IActionCaseCommandHandler : ICommandHandler<bool, ActionCaseCommand>
    {
    }
}
