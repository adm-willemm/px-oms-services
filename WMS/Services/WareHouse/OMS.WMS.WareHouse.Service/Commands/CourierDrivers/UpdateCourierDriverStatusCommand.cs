using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.CourierDrivers;

public record UpdateCourierDriverStatusCommand(CourierDriverDto CourierDriverDto) : IRequest<OMSResponse>;