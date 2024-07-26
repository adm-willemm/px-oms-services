
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateApprovalTypeCommand(BuildingBlocks.Domain.Models.ApprovalTypeDto model) : IRequest<OMSResponse>;