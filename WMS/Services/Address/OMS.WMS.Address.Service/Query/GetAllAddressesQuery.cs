using BuildingBlocks.Domain.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace OMS.WMS.Address.Service.Query
{
    public class GetAllAddressesQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.GetAddressFilter Filter) : IRequest<OMSResponse> { }
}
