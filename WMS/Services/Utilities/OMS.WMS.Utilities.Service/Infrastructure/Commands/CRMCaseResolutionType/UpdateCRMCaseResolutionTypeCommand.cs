
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateCRMCaseResolutionTypeCommand(BuildingBlocks.Domain.Models.CRMCaseResolutionTypeDto model) : IRequest<OMSResponse>;