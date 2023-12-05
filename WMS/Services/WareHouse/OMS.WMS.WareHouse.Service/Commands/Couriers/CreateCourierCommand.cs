using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.Courier;

public record CreateCourierCommand(CourierDto CourierDto) : IRequest<OMSResponse>;