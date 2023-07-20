using OMS.WMS.Retailer.Data.Requests.Address;

namespace OMS.WMS.Retailer.Service.Command.Address;

public record CreateAddressCommand(CreateAddressRequest CreateAddressRequest) : IRequest<OMSResponse>;