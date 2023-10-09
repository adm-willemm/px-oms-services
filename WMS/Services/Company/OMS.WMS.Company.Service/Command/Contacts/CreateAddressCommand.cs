using OMS.WMS.Company.Data.Requests.Address;

namespace OMS.WMS.Company.Service.Command.Address;

public record CreateAddressCommand(CreateAddressRequest CreateAddressRequest) : IRequest<OMSResponse>;