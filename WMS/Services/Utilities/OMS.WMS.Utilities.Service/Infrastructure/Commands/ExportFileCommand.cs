using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace OMS.WMS.Utilities.Service.Infrastructure.Commands
{
    public class ExportFileCommand : IRequest<OMSResponse>
    {
        public string ExportPath { get; }
        public string executionTime { get; }
        public string SFTPPath { get; }
        public string SFTPUser { get; }
        public string SFTPP { get; }
        public string SFTPHost { get; }
        public int port { get; }
        public bool ExecuteOnStart { get; }
        public string LogPath { get; }
        public string LogFile { get; }
        public bool EnableLogging { get; }

        public Guid ModifiedBy { get; set; }
        public bool UseSFTP { get; set; }
        public string RIDs { get; set; }
        
        public ExportFileCommand(string _exportPath, string _executionTime, string _SFTPHost, string _SFTPUser, string _SFTPP, string _SFTPPath, bool _ExecuteOnStart, string _LogPath, string _LogFile, int _port, bool _enableLogging, Guid _modifiedBy, bool _useSFTP, string _RIDs = null)
        {
            ExportPath = _exportPath;
            port = _port;
            executionTime = _executionTime;
            SFTPHost = _SFTPHost;
            SFTPP = _SFTPP;
            SFTPPath = _SFTPPath;
            SFTPUser = _SFTPUser;
            ExecuteOnStart = _ExecuteOnStart;
            LogPath = _LogPath;
            LogFile = _LogFile;
            EnableLogging = _enableLogging;
            ModifiedBy = _modifiedBy;
            RIDs = _RIDs;
            UseSFTP = _useSFTP;

        }
    }
}
