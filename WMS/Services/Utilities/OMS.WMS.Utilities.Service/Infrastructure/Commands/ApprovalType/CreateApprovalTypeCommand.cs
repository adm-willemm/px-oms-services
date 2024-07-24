
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateApprovalTypeCommand(BuildingBlocks.Domain.Models.ApprovalTypeDto model) : IRequest<OMSResponse> { }