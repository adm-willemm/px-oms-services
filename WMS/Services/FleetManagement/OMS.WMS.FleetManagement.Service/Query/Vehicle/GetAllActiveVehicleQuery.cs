using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.FleetManagement.Service.Query.Vehicles;

public record GetAllActiveVehicleQuery() : IRequest<OMSResponse>;