using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.Couriers;

public record UpdateCourierCommand(CourierDto CourierDto) : IRequest<OMSResponse>;