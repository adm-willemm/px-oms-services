using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands
{
    public interface IUpdateCaseCommandHandler : ICommandHandler<bool, CRUDCaseCommand>
    {
    }
}
