
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateAddressTypeCommand(BuildingBlocks.Domain.Models.AddressTypeDto model) : IRequest<OMSResponse>;