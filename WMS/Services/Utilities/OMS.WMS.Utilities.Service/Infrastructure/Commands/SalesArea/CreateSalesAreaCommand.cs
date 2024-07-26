
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateSalesAreaCommand(BuildingBlocks.Domain.Models.SalesAreaDto model) : IRequest<OMSResponse> { }