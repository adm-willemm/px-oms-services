using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Microsoft.AspNetCore.Mvc.Filters;
using OMS.WMS.Inventory.Service.Contract;

namespace OMS.WMS.Inventory.Api.Filters 
{
    public class ValidateProductExistsFilter : IAsyncActionFilter
    {
        private readonly IProductService _productSvc;  
        public ValidateProductExistsFilter(IProductService productService)
        {
            _productSvc = productService; 
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            string productId = FilterHelper.GetContextArgumentToValidate(context, "ProductId").ToString(); 

            Product? product = await _productSvc.GetProductByIdAsync(Guid.Parse(productId));

            if (product.IsNull())
            {
                var response = new ObjectResult( new OMSResponse
                {
                    Status = false,
                    ResponseCode = ApiStatusConstants.UnprocessableEntity,
                    ResponseMessage = $"Invalid Product Id",
                    ResponseData = product
                })
                {
                    StatusCode = ApiStatusConstants.UnprocessableEntity
                };
                context.Result = response;
            }
            else
            { 
                context.HttpContext.Items.Add("product", product);
                await next();
            }
        }
    }
}
