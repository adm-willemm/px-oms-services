using System.Collections;
using System.Linq.Expressions;
using System.Reflection;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Hosting;
using OMS.WMS.Data;
using OMS.WMS.Data.Services;
using OMS.WMS.Models.Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OMS.WMS.MasterData.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QueryController : ControllerBase
    {
        private readonly OMSWMSDbContext context;
        private readonly IMemoryCache cache;

        public QueryController(
                        Data.OMSWMSDbContext dbctxt,
                        IMemoryCache cche
                        )
        {
            this.context = dbctxt;
            this.cache = cche;
        }

        /// <summary>
        /// Get a list of entities by type name, as specified in namespace: OMS.WMS.Models.Entities
        /// NB! case insensitive with '-' or ' '
        /// </summary>
        /// <param name="typename">type name being requested</param>
        /// <param name="token">caller cancellation token</param>
        /// <returns></returns>
        [HttpGet("GetAll/{typename}")]
        [ResponseCache(CacheProfileName = Framework.Enums.Constants.DefaultCachePolicyName)]
        public async Task<IActionResult> GetAll(string typename, CancellationToken token = default)
        {
            try
            {
                //  use any model type from the target namespace library, to get the 'entities' assembly, resolve the type handling for syntax: 'prefix{-,  }suffix', invalid spelling/namoing returns exceptions
                var assy = Assembly.GetAssembly(typeof(Models.Entities.Warehouse));
                typename = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(typename).Replace("-", "").Replace(" ", "");
                var type = assy?.GetType($"{typeof(Warehouse).Namespace}.{typename.Split('.').Last()}");

                if(type is null)
                {
                    return await Utilities.ResponseHandler.BadRequest(new InvalidDataException($"Unsupported type: `{typename}`"));
                }

                if (cache.TryGetValue(type, out IActionResult? data))
                {
                    return Ok(data);
                }
                else
                {
                    //
                    //  once we have a valid type, resolve the default filter expression: (model => model.IsActive)
                    var parameter = Expression.Parameter(type);
                    var filter = Expression.Lambda(Expression.Property(parameter, "IsActive"), parameter);

                    //  extract the generic method & invoke with our requirement
                    //  nb! casting to derived-return type proved difficult & was resolved with action-result which ignores dynamic type & simply emits json
                    MethodInfo? method = context.GetType().GetMethod("GetAllAsync")?.MakeGenericMethod(type);
                    var result = method?.Invoke(context, new object[] { filter, token });
                    
                    var methodResult = result?.GetType()?.GetProperty("Result")?.GetValue(result);

                    return await Utilities.ResponseHandler.Success(methodResult);
                }
            }
            catch (Exception ex)
            {
                return await Utilities.ResponseHandler.BadRequest(ex);
            }
        }
        
        /// <summary>
        /// alternative methodology requiring type-specific implementation!!!
        /// </summary>
        /// <param name="token">caller cancellation token</param>
        /// <returns>list of supported countries</returns>
        [HttpGet("GetCountries")]
        public async Task<IActionResult> GetCountries(CancellationToken token = default)
        {
            try
            {
                var data = await this.context.GetAllAsync<Models.Entities.Country>(m => m.IsActive, token);

                return await Utilities.ResponseHandler.Success(data.Adapt<Models.WarehouseTypeDto>());
            }
            catch (Exception ex)
            {
                return await Utilities.ResponseHandler.BadRequest(ex);
            }
        }
    }
}
