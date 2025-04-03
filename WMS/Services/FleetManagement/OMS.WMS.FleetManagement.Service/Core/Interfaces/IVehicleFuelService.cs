using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.FleetManagement.Data.Filters;
using OMS.WMS.FleetManagement.Service.Commands.VehicleRepair;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.FleetManagement.Service.Core.Interfaces
{
    public interface IVehicleFuelService
    {
        Task<PageData<VehicleFuel>> GetAllVehiclesFuel(BuildingBlocks.Domain.Models.PaginationModel paginationModel, GetVehiclesFuelFilter VehicleFilter);
        Task<bool> UpdateVehicleFuel(VehicleFuel vehicleFuel);
        Task<VehicleFuel> GetVehicleFuelById(Guid id);
        Task<VehicleFuel> CreateVehicleFuel(VehicleFuel vehicleFuel);
        Task<bool> SoftDeleteVehicleFuel(Guid vehicleFuelId, Guid modifiedById);
    }
}
