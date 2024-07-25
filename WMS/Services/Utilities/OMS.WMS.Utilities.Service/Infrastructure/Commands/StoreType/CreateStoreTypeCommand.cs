
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateStoreTypeCommand(BuildingBlocks.Domain.Models.StoreTypeDto model) : IRequest<OMSResponse> { }