
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateCRMCaseTypeCommand(BuildingBlocks.Domain.Models.CRMCaseTypeDto model) : IRequest<OMSResponse> { }