
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateJobCardTypeCommand(BuildingBlocks.Domain.Models.JobCardTypeDto model) : IRequest<OMSResponse>;