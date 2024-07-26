using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace OMS.WMS.Utilities.Service.Infrastructure.Commands
{
    public class GetRetailersUploaded : IRequest<OMSResponse>
    {
        public Guid? ModifiedById { get; set; }
        public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; }

        public GetRetailersUploaded(BuildingBlocks.Domain.Models.PaginationModel pagination, Guid _ModifiedById = default(Guid))
        {
            ModifiedById = _ModifiedById; 
            Pagination = pagination;
        }
    }
}
