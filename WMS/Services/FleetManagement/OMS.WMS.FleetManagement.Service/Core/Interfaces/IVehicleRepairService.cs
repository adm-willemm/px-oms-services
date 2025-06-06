using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.FleetManagement.Data.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.FleetManagement.Service.Core.Interfaces
{
    public interface IVehicleRepairService
    {
        Task<PageData<VehicleRepair>> GetAllVehiclesRepair(BuildingBlocks.Domain.Models.PaginationModel paginationModel, GetVehiclesRepairFilter VehicleFilter);
        Task<bool> UpdateVehicleRepair(VehicleRepair vehicleRepair);
        Task<VehicleRepair> GetVehicleRepairById(Guid id);
        Task<VehicleRepair> CreateVehicleRepair(VehicleRepair vehicleRepair);

        Task<bool> SoftDeleteVehicleRepair
            (Guid vehicleRepairId, Guid modifiedById);

        Task<bool> IsVehicleAlreadyInForRepair(VehicleRepair vehicleRepair, bool IsUpdate = false);

        Task<bool> IsDriverAlreadyAllocatedToRepair(VehicleRepair vehicleRepair, bool IsUpdate = false);
    }
}
