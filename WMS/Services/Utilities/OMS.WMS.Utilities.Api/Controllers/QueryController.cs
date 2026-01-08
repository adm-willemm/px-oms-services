using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Request;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using OMS.WMS.Company.Service.Query.Retailer;
using OMS.WMS.Data;
using OMS.WMS.Utilities.Service.Infrastructure.Commands;
using OMS.WMS.Utilities.Service.Query;
using System.Linq.Expressions;
using System.Reflection;
using static System.Net.WebRequestMethods;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OMS.WMS.Utilities.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class QueryController : ControllerBase
    {
        private readonly IMediator _mediator;


        private readonly OMSWMSDbContext context;
        private readonly IMemoryCache cache;
        private readonly IConfiguration configuration;

        public QueryController(IMediator mediator, Data.OMSWMSDbContext dbctxt, IMemoryCache cche, IConfiguration _configuration)
        {
            _mediator = mediator;
            context = dbctxt;
            cache = cche;
            configuration = _configuration;
        }
        //public QueryController(
        //                Data.OMSWMSDbContext dbctxt,
        //                IMemoryCache cche
        //                )
        //{
        //    context = dbctxt;
        //    cache = cche;
        //}

        /// <summary>
        /// Get a list of entities by type name, as specified in namespace: OMS.WMS.Models.Entities
        /// NB! case insensitive with '-' or ' '
        /// </summary>
        /// <param name="typename">type name being requested</param>
        /// <param name="token">caller cancellation token</param>
        /// <returns></returns>
        [HttpGet("GetAll/{typename}")]
        [ResponseCache(CacheProfileName = CacheConstants.DefaultCachePolicyName)]
        public async Task<IActionResult> GetAll(string typename, CancellationToken token = default)
        {
            try
            {
                //  use any model type from the target namespace library, to get the 'entities' assembly, resolve the type handling for syntax: 'prefix{-,  }suffix', invalid spelling/namoing returns exceptions
                var assy = Assembly.GetAssembly(typeof(Warehouse));
                typename = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(typename).Replace("-", "").Replace(" ", "");
                var type = assy?.GetType($"{typeof(Warehouse).Namespace}.{typename.Split('.').Last()}");

                if (type is null)
                {
                    return await ResponseHandler.BadRequest(new InvalidDataException($"Unsupported type: `{typename}`"));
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

                    return await ResponseHandler.Success(methodResult);
                }
            }
            catch (Exception ex)
            {
                return await ResponseHandler.BadRequest(ex);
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
                var data = await context.GetAllAsync<Country>(m => m.IsActive, token);

                return await ResponseHandler.Success(data.Adapt<WarehouseTypeDto>());
            }
            catch (Exception ex)
            {
                return await ResponseHandler.BadRequest(ex);
            }
        }

        [HttpGet("GetCurrencies")]
        public async Task<IActionResult> GetCurrencies()
        {
            var response = await _mediator.Send(new GetCurrenciesQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpPost("GetMagisterialDistricts")]
        public async Task<IActionResult> GetMagisterialDistricts([FromBody] GetMagisterialDistrictsRequest request)
        {
            var response = await _mediator.Send(new GetMagisterialDistrictsQuery(request.Pagination, request.Filter));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet("GetVATTypes")]
        public async Task<IActionResult> GetVATTypes()
        {
            var response = await _mediator.Send(new GetVATTypesQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet("GetB2BChannels")]
        public async Task<IActionResult> GetB2BChannels()
        {
            var response = await _mediator.Send(new GetB2BChannelsQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet("GetBusinessDays")]
        public async Task<IActionResult> GetBusinessDays()
        {
            var response = await _mediator.Send(new GetBusinessDaysQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet("GetSalesAreas")]
        public async Task<IActionResult> GetSalesAreas()
        {
            var response = await _mediator.Send(new GetSalesAreasQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet("GetTemplateNames")]
        public async Task<IActionResult> GetTemplateNames()
        {
            var response = await _mediator.Send(new GetTemplateNamesQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet("GetWHTClasses")]
        public async Task<IActionResult> GetWHTClasses()
        {
            var response = await _mediator.Send(new GetWHTClassesQuery());
            return StatusCode(response.ResponseCode, response);
        }
        [HttpPost, Route("ExportFile")]
        public async Task<IActionResult> ExportFile(FileExportRequest fileExportRequest)
        {
            bool useSFTP = configuration.GetValue<bool>("FileExportConfiguration:UseSFTP");
            string? ExportPath = configuration.GetValue<string>("FileExportConfiguration:ExportPath");
            string? executionTime = configuration.GetValue<string>("FileExportConfiguration:ExecutionTime");
            bool ExecuteOnStart = configuration.GetValue<bool>("FileExportConfiguration:ExecuteOnStart");
            string? SFTPHost = configuration.GetValue<string>("FileExportConfiguration:SFTPHost");
            string? SFTPUser = configuration.GetValue<string>("FileExportConfiguration:SFTPUser");
            string? SFTPP = configuration.GetValue<string>("FileExportConfiguration:SFTPP");
            string? SFTPPath = configuration.GetValue<string>("FileExportConfiguration:SFTPPath");
            string? LogPath = configuration.GetValue<string>("FileExportConfiguration:LogPath");
            string? LogFile = configuration.GetValue<string>("FileExportConfiguration:LogFile");
            int port = configuration.GetValue<int>("FileExportConfiguration:Port");
            bool EnableLogging = configuration.GetValue<bool>("FileExportConfiguration:EnableLogging");

            string RIDs = string.Empty;
            foreach (string s in fileExportRequest.RIDs)
                RIDs += s + ",";

            RIDs = RIDs.Remove(RIDs.Length - 1, 1);

            var response = await _mediator.Send(new ExportFileCommand(ExportPath, executionTime, SFTPHost, SFTPUser, SFTPP, SFTPPath, ExecuteOnStart, LogPath, LogFile, port, EnableLogging, fileExportRequest.ModifiedBy, useSFTP, RIDs));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpPost, Route("GetRetailersUploaded")]
        public async Task<IActionResult> GetRetailersUploaded(GetRetailersUploadedRequest request)
        {
            var response = await _mediator.Send(new GetRetailersUploaded(request.Pagination, request.Filter.modifiedBy.HasValue ? request.Filter.modifiedBy.Value : default(Guid)));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet("GetGroupOptions")]
        public async Task<IActionResult> GetGroupOptions()
        {
            var response = await _mediator.Send(new GetGroupOptionsQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet("GetKeyAccountOptions")]
        public async Task<IActionResult> GetKeyAccountOptions()
        {
            var response = await _mediator.Send(new GetKeyAccountOptionsQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet("GetTellerSSTs")]
        public async Task<IActionResult> GetTellerSSTs()
        {
            var response = await _mediator.Send(new GetTellerSSTsQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetDocumentById/{id}")]
        public async Task<IActionResult> GetDocumentById(Guid id)
        {
            var response = await _mediator.Send(new GetDocumentByIdQuery(id));
            return StatusCode(ApiStatusConstants.OK, response);
        }
    }
}