using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.FleetManagement.Data.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.FleetManagement.Service.Core.Interfaces
{
    public interface IReportService
    {
        Task<PageData<vwFleetManagement>> GetFleetManagement(BuildingBlocks.Domain.Models.PaginationModel paginationModel, GetFleetManagementFilter filter);
        Task<IEnumerable<vwFleetManagement>> GetPrintFleetManagement(GetFleetManagementFilter filter);
    }
}
