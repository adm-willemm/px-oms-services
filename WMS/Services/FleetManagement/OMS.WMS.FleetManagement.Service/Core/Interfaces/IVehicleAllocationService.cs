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
    public interface IVehicleAllocationService
    {
        Task<PageData<VehicleAllocation>> GetAllVehiclesAllocation(BuildingBlocks.Domain.Models.PaginationModel paginationModel, GetVehiclesAllocationFilter VehicleFilter);
        Task<bool> UpdateVehicleAllocation(VehicleAllocation vehicleAllocation);
        Task<VehicleAllocation> GetVehicleAllocationById(Guid id);
        Task<VehicleAllocation> CreateVehicleAllocation(VehicleAllocation vehicleAllocation);

        Task<bool> SoftDeleteVehicleAllocation(Guid vehicleAllocationId, Guid modifiedById);

        Task<bool> IsVehicleAlreadyAllocated(VehicleAllocation vehicleAllocation, bool IsUpdate = false);

        Task<bool> IsVehicleAlreadyAllocatedSameDay(VehicleAllocation vehicleAllocation);

        Task<bool> IsDriverAlreadyAllocated(VehicleAllocation vehicleAllocation, bool IsUpdate = false);
    }
}
