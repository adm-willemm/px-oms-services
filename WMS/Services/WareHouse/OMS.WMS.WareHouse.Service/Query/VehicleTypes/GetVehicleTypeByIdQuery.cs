namespace OMS.WMS.WareHouse.Service.Query.VehicleTypes;

public record GetVehicleTypeByIdQuery(int VehicleTypeId) : IRequest<OMSResponse>;