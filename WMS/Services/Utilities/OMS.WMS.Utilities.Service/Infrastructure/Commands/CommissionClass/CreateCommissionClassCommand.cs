
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateCommissionClassCommand(BuildingBlocks.Domain.Models.CommissionClassDto model) : IRequest<OMSResponse> { }