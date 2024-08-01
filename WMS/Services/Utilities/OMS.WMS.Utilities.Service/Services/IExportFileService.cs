using BuildingBlocks.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Utilities.Service.Services
{
    public interface IExportFileService
    {
        Task<bool> ExportFile(string _exportPath, string _executionTime, string _SFTPHost, string _SFTPUser, string _SFTPP, string _SFTPPath, bool _ExecuteOnStart, string _LogPath, string _LogFile, int _port, bool _EnableLogging, Guid ModifiedBy, bool UseSFTP, string? RIDs);

        Task<List<RetailerImportDetailDTO>> GetRetailersUploaded(Guid userId = default(Guid));
    }
}
