using OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;
using OMS.WMS.Inventory.Service.Models.Input;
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
            Order order = await _productService.PlaceProductOrder(command.CreateProductOrderInputModel);
            OrderResponse orderResponse = new OrderResponse()
            {
                CRMCaseReference = order.RetailerId.ToString(),
                CRMConsumableorderDate = order.Created,
                CRMConsumablesStatus = order.OrderStatus.Name,
                ErrorMessage = string.Empty
            };
            return OMSResponse.SuccessResponse(orderResponse);
        }
    }
}
