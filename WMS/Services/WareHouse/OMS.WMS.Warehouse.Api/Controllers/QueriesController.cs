using Microsoft.AspNetCore.Mvc;

namespace OMS.WMS.Warehouse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QueriesController : ControllerBase
    {
        ////private readonly Data.Services.IRepositoryService<Models.Entities.WarehouseType> warehouseTypeRepository;
        ////private readonly Data.Services.IRepositoryService<Models.Entities.Warehouse> warehouseRepository;

        //public QueriesController(
        //                Data.Services.IRepositoryService<Models.Entities.WarehouseType> iwhtrepsvc,
        //                Data.Services.IRepositoryService<Models.Entities.Warehouse> iwhrepsvc)
        //{
        //    this.warehouseTypeRepository = iwhtrepsvc;
        //    this.warehouseRepository = iwhrepsvc;
        //}

        //[HttpGet("GetWarehouseTypes")]
        //public async Task<IActionResult> GetWarehouseTypes(CancellationToken token = default)
        //{
        //    try
        //    {
        //        var data = await this.warehouseTypeRepository.GetAllAsync(m => m.IsActive, token);
        //        return await Utilities.ResponseHandler.Success(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return await Utilities.ResponseHandler.BadRequest(ex);
        //    }
        //}
        //[HttpGet("GetWarehouses")]
        //public async Task<IActionResult> GetWarehouses(CancellationToken token = default)
        //{
        //    try
        //    {
        //        var data = await this.warehouseTypeRepository.GetAllAsync(m => m.IsActive, token);
        //        return await Utilities.ResponseHandler.Success(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return await Utilities.ResponseHandler.BadRequest(ex);
        //    }
        //}
        
    }
}
