using OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers
{
    internal class PlaceOrderCommandHandler : IRequestHandler<PlaceProductOrderCommand, OMSResponse>
    {
        private readonly IProductService _productService;

        public PlaceOrderCommandHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<OMSResponse> Handle(PlaceProductOrderCommand command, CancellationToken cancellationToken)
        {
            Order order = new();
            HttpContext context = HttpContextHelper.Current;                                  

            order = await _productService.PlaceProductOrder(command.CreateProductOrderInputModel);            
            return OMSResponse.SuccessResponse(order);
        }
    }
}
