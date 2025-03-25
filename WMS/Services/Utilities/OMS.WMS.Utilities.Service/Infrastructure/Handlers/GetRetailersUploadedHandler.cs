using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Utilities.Service.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers
{
    public class GetRetailersUploadedHandler : IRequestHandler<GetRetailersUploaded, OMSResponse>
    {
        private readonly Services.IExportFileService _exportService;

        public GetRetailersUploadedHandler(Services.IExportFileService exportService)
        {
            _exportService = exportService;
        }                

        public async Task<OMSResponse> Handle(GetRetailersUploaded request, CancellationToken cancellationToken)
        {
            var response = await _exportService.GetRetailersUploaded(request.ModifiedById.Value);
            return OMSResponse.CustomExistsResponse(
                    new
                    {

                        RetailerImports = response,
                        CurrentPage = request.Pagination.Page,
                        PageSize = request.Pagination.PageSize,
                        OrderBy = request.Pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(response.Count / (double)request.Pagination.PageSize)
                    });
        }
    }
}
