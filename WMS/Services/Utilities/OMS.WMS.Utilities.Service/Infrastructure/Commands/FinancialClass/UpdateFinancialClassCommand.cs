
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateFinancialClassCommand(BuildingBlocks.Domain.Models.FinancialClassDto model) : IRequest<OMSResponse>;