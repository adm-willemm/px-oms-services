
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateJobCardTypeCommand(BuildingBlocks.Domain.Models.JobCardTypeDto model) : IRequest<OMSResponse> { }