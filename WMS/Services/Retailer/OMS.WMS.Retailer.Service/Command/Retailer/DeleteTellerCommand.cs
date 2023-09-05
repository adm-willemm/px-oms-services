namespace OMS.WMS.Retailer.Service.Command.Retailer;

public record DeleteTellerCommand(Guid TellerId, Guid RetailerId) : IRequest<OMSResponse>;