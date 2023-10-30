using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.CourierDrivers;

public record CreateCourierDriverCommand(CourierDriverDto CourierDriverDto) : IRequest<OMSResponse>;