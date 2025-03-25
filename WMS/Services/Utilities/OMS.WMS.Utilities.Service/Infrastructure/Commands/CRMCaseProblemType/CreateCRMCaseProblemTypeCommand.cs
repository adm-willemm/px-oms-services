
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateCRMCaseProblemTypeCommand(BuildingBlocks.Domain.Models.CRMCaseProblemTypeDto model) : IRequest<OMSResponse> { }