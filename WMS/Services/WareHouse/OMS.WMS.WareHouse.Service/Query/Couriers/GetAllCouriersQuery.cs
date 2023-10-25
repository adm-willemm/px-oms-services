using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Query.Couriers;

public record GetAllCouriersQuery(PaginationModel PaginationModel) : IRequest<OMSResponse>;