namespace OMS.WMS.Retailer.Service.Command.Retailer;

public record DeleteTerminalCommand(Guid RetailerId, Guid TellerId) : IRequest<OMSResponse>;