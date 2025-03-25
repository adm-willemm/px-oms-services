
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateCRMCaseTypeCommand(BuildingBlocks.Domain.Models.CRMCaseTypeDto model) : IRequest<OMSResponse>;