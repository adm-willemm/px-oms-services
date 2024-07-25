
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateStoreTypeCommand(BuildingBlocks.Domain.Models.StoreTypeDto model) : IRequest<OMSResponse>;