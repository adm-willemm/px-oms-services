using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.FleetManagement.Data.Filters;
using OMS.WMS.FleetManagement.Data.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.FleetManagement.Service.Core.Interfaces
{
    public interface IVehicleService
    {
        Task<PageData<Vehicle>> GetAllVehicles(BuildingBlocks.Domain.Models.PaginationModel paginationModel, GetVehiclesFilter VehicleFilter);
        Task<bool> UpdateVehicle(Vehicle vehicle);
        Task<Vehicle> GetVehicleById(Guid id);
        Task<Vehicle> CreateVehicle(Vehicle vehicle);
        Task<IEnumerable<Vehicle>> GetAllActiveVehicles();
        Task<bool> SoftDeleteVehicle(Guid vehicleId, Guid modifiedById);
        Task<IEnumerable<AllocatedVehicleResponse>> GetAllAllocatedVehicles();

        Task<IEnumerable<AllocatedVehicleDetailResponse>> GetAllAllocatedVehicleDetails();
    }
}
