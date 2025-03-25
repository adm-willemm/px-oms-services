using BuildingBlocks.Domain.Models;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers
{
    public class GetProdutcListQueryHandler : IRequestHandler<GetProdutcListQuery, List<ProductDto>>
    {
        IProductService _productService;
        public GetProdutcListQueryHandler(IProductService productService)
        {
            _productService = productService;
        }

        async Task<List<ProductDto>> IRequestHandler<GetProdutcListQuery, List<ProductDto>>.Handle(GetProdutcListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _productService.GetProductList();               
                return data.Adapt<List<ProductDto>>();
            }
            catch(Exception ex)
            {
                throw;
            }
                       
        }
    }
}
