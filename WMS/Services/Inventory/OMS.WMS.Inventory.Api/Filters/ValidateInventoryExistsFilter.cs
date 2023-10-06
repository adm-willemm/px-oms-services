using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Microsoft.AspNetCore.Mvc.Filters;
using OMS.WMS.Inventory.Service.Contract;

namespace OMS.WMS.Inventory.Api.Filters
{
    using BuildingBlocks.Domain.Entities;

    public class ValidateInventoryExistsFilter : IAsyncActionFilter 
    {
        private readonly IInventoryService _inventorySvc;
        public ValidateInventoryExistsFilter(IInventoryService inventoryService)
        {
            _inventorySvc = inventoryService;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            string inventoryId = FilterHelper.GetContextArgumentToValidate(context, "InventoryId").ToString();

            Inventory? inventory = await _inventorySvc.GetInventoryByIdAsync(Guid.Parse(inventoryId));

            if (inventory.IsNull())
            {
                var response = new ObjectResult(new OMSResponse
                {
                    Status = false,
                    ResponseCode = ApiStatusConstants.UnprocessableEntity,
                    ResponseMessage = $"Invalid Inventory Id",
                    ResponseData = inventory
                })
                {
                    StatusCode = ApiStatusConstants.UnprocessableEntity
                };
                context.Result = response;
            }
            else
            {
                context.HttpContext.Items.Add("inventory", inventory);
                await next();
            }
        }
    }
}
