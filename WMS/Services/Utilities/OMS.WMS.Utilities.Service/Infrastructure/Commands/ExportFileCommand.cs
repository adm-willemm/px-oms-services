using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Utilities.Service.Infrastructure.Commands
{
    public class ExportFileCommand : IRequest<OMSResponse>
    {
        public string _exportPath { get; }
        public ExportFileCommand(string exportPath)
        {
            _exportPath = exportPath;
        }
    }
}
