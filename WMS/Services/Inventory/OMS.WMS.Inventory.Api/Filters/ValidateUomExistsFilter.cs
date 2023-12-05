using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OMS.WMS.Inventory.Api.Filters 
{
    using BuildingBlocks.Domain.Entities;
    using OMS.WMS.Inventory.Service.Contract;

    public class ValidateUomExistsFilter : IAsyncActionFilter 
    {
        private readonly IUomService _uomSvc;
        public ValidateUomExistsFilter(IUomService uomService)
        {
            _uomSvc = uomService;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            int uomId = Convert.ToInt32(FilterHelper.GetContextArgumentToValidate(context, "UomId"));

            UOM? uom = await _uomSvc.GetUomByIdAsync(uomId);

            if (uom.IsNull())
            {
                var response = new ObjectResult(new OMSResponse
                {
                    Status = false,
                    ResponseCode = ApiStatusConstants.UnprocessableEntity,
                    ResponseMessage = $"Invalid Uom Id",
                    ResponseData = uom
                })
                {
                    StatusCode = ApiStatusConstants.UnprocessableEntity
                };
                context.Result = response;
            }
            else
            {
                context.HttpContext.Items.Add("uom", uom);
                await next();
            }
        }
    }
}
