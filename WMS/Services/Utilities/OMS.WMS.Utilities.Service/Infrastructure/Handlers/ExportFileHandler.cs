using Mapster;
using OMS.WMS.Utilities.Service.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers
{
    public class ExportFileHandler : IRequestHandler<ExportFileCommand, OMSResponse>
    {
        private readonly Services.IExportFileService _exportService;

        public ExportFileHandler(Services.IExportFileService exportService)
        {
            _exportService = exportService;
        }        
        public async Task<OMSResponse> Handle(ExportFileCommand request, CancellationToken cancellationToken)
        {
            var response = await _exportService.ExportFile(request.ExportPath, request.executionTime, request.SFTPHost, request.SFTPUser, request.SFTPP, request.SFTPPath,
                request.ExecuteOnStart,request.LogPath, request.LogFile, request.port, request.EnableLogging, request.ModifiedBy, request.UseSFTP, request.RIDs);
            var data = response.Adapt<bool>();
            return OMSResponse.CustomExistsResponse(data);
        }
    }
}
