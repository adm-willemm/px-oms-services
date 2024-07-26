
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateITCRiskTypeCommand(BuildingBlocks.Domain.Models.ITCRiskTypeDto model) : IRequest<OMSResponse> { }