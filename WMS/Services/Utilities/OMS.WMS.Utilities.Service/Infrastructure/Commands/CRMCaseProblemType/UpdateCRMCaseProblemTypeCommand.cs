
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateCRMCaseProblemTypeCommand(BuildingBlocks.Domain.Models.CRMCaseProblemTypeDto model) : IRequest<OMSResponse>;