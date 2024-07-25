
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateUOMCommand(BuildingBlocks.Domain.Models.UOMDto model) : IRequest<OMSResponse>;