using BuildingBlocks.Domain.Models;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers
{
    public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, List<OrderDto>>
    {
        IProductService _productService;
        public GetOrdersQueryHandler(IProductService productService)
        {
            _productService = productService;
        }

        async Task<List<OrderDto>> IRequestHandler<GetOrdersQuery, List<OrderDto>>.Handle(GetOrdersQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _productService.GetOrders();
                return data.Adapt<List<OrderDto>>();
            }
            catch(Exception ex)
            {
                throw;
            }
                       
        }
    }
}
