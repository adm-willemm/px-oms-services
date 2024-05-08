using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Utilities.Service.Services
{
    public interface IExportFileService
    {
        Task<bool> ExportFile(string exportPath);
    }
}
