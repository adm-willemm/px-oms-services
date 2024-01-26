using OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;
using OMS.WMS.Inventory.Service.Models.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers
{
    public class GetChildProductsCommandHandler : IRequestHandler<GetChildProductsQuery, OMSResponse>
    {
        private readonly IProductService _productService;

        public GetChildProductsCommandHandler(IProductService productService)
        {
            _productService = productService;
        }
        public async Task<OMSResponse> Handle(GetChildProductsQuery request, CancellationToken cancellationToken)
        {
            var productPaginatedData = new ProductOutputPaginatedData();
            var data = await _productService.GetChildProducts(request.pagination, request.parentProductId);
            var mappedData = data.EntityData.Adapt(productPaginatedData.ProductData);

            ProductOutputPaginatedData pagedData = new()
            {
                TotalProducts = data.TotalCount,
                ProductData = mappedData
            };
            var details = PagedList<ProductOutputModel>.Create(mappedData!, request.pagination.Page, request.pagination.PageSize, pagedData.TotalProducts);

            if (details.IsNull())
            {
                return OMSResponse.CustomExistsResponse(details);
            }

            pagedData.TotalPages = details.TotalPages;
            pagedData.TotalProducts = details.TotalCount;
            pagedData.CurrentPage = details.CurrentPage;
            pagedData.PageSize = details.PageSize;

            //pagedData.ProductData!.SortByProperty(c => c.Created, sortBy: query.pagination.SortBy);
            return OMSResponse.CustomExistsResponse(pagedData);
        }
    }
}
