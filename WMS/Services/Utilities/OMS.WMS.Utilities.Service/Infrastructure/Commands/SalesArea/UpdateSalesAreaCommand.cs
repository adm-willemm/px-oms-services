
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateSalesAreaCommand(BuildingBlocks.Domain.Models.SalesAreaDto model) : IRequest<OMSResponse>;