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
    public interface IVehicleReturnService
    {
        Task<PageData<VehicleReturn>> GetAllVehiclesReturn(BuildingBlocks.Domain.Models.PaginationModel paginationModel, GetVehiclesReturnFilter VehicleFilter);
        Task<bool> UpdateVehicleReturn(VehicleReturn vehicleReturn);
        Task<VehicleReturn> GetVehicleReturnById(Guid id);
        Task<VehicleReturn> CreateVehicleReturn(VehicleReturn vehicleReturn);

        Task<bool> SoftDeleteVehicleReturn(Guid vehicleReturnId, Guid modifiedById);

        Task<bool> IsVehicleReturnGreaterThanAllocation(VehicleReturn vehicleReturn);
        bool IsVehicleReturnDateGreaterThanToday(VehicleReturn vehicleReturn);

        Task<bool> IsVehicleAlreadyReturned(VehicleReturn vehicleReturn);

        Task<bool> IsDriverAlreadyReturned(VehicleReturn vehicleReturn, bool IsUpdate = false);
    }
}
