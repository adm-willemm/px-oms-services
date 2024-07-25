
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateCRMCaseResolutionTypeCommand(BuildingBlocks.Domain.Models.CRMCaseResolutionTypeDto model) : IRequest<OMSResponse> { }