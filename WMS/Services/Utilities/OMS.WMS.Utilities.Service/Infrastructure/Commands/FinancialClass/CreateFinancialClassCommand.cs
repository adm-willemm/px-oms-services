
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateFinancialClassCommand(BuildingBlocks.Domain.Models.FinancialClassDto model) : IRequest<OMSResponse> { }