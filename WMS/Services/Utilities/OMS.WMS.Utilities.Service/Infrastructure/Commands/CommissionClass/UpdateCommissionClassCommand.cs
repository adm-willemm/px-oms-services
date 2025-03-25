
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateCommissionClassCommand(BuildingBlocks.Domain.Models.CommissionClassDto model) : IRequest<OMSResponse>;