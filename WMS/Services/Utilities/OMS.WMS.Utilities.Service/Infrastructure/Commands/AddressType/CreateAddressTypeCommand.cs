
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateAddressTypeCommand(BuildingBlocks.Domain.Models.AddressTypeDto model) : IRequest<OMSResponse> { }